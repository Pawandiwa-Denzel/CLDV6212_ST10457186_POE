using System.Text;
using System.Text.Json;
using ABCRetailors.Models;
using AspNetCoreGeneratedDocument;
using Azure;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Azure.Storage.Queues;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Mvc;


namespace ABCRetailors.Controllers
{

    public class StorageController : Controller
    {
        private readonly TableClient _customers;
        private readonly TableClient _products;
        private readonly BlobContainerClient _media;
        private readonly QueueClient _orders;
        private readonly ShareClient _contracts;
        private readonly string _accountName;
        private readonly string _accountKey;

        public StorageController(
            TableServiceClient tableSvc,
            BlobServiceClient blobSvc,
            QueueServiceClient queueSvc,
            ShareServiceClient shareSvc)
        {
            _customers = tableSvc.GetTableClient("Customers");
            _products = tableSvc.GetTableClient("Products");
            _media = blobSvc.GetBlobContainerClient("media");
            _orders = queueSvc.GetQueueClient("orders");
            _contracts = shareSvc.GetShareClient("contracts");

            // Pull account name/key to build SAS (from connection string)
            var cs = blobSvc?.Uri?.Host ?? "";

            _accountName = blobSvc.AccountName;
            _accountKey = "";
        }


        public async Task<IActionResult> Index()
        {
            ViewBag.Customers = _customers.Query<CustomerEntity>().ToList();
            ViewBag.Products = _products.Query<ProductEntity>().ToList();

            // List blobs with short-lived SAS for display
            var blobs = new List<(string Name, Uri Url)>();
            await foreach (var item in _media.GetBlobsAsync())
            {
                var sas = GetBlobReadSas(item.Name, TimeSpan.FromHours(1));
                blobs.Add((item.Name, sas));
            }
            ViewBag.Blobs = blobs;

            // Peek latest 10 queue messages (non-destructive)
            var peeked = await _orders.PeekMessagesAsync(10);
            ViewBag.Queue = peeked.Value.Select(m => m.MessageText).ToList();

            // List files in Azure Files
            var root = _contracts.GetRootDirectoryClient();
            var fileNames = new List<string>();
            await foreach (ShareFileItem fi in root.GetFilesAndDirectoriesAsync())
            {
                if (!fi.IsDirectory) fileNames.Add(fi.Name);
            }
            ViewBag.Files = fileNames;

            return View();
        }


        //  Queues: send a custom message
        [HttpPost]
        public async Task<IActionResult> Enqueue(string imageName, string processingOrder)
        {
            var payload = new { imageName, processingOrder };
            await _orders.SendMessageAsync(
                Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload))));
            return RedirectToAction(nameof(Views_Home_Index));
        }

        // Queues: dequeue one (simulate worker)
        [HttpPost]
        public async Task<IActionResult> DequeueOne()
        {
            var msg = await _orders.ReceiveMessageAsync(TimeSpan.FromMinutes(2));
            if (msg.Value != null)
            {
                // Here you would “process” the item...
                await _orders.DeleteMessageAsync(msg.Value.MessageId, msg.Value.PopReceipt);
            }
            return RedirectToAction(nameof(Views_Home_Index));
        }

        //  Files (File Shares): upload contract
        [HttpPost]
        public async Task<IActionResult> UploadContract(IFormFile file)
        {
            if (file == null || file.Length == 0) return RedirectToAction(nameof(Index));

            var root = _contracts.GetRootDirectoryClient();
            var remote = root.GetFileClient(Guid.NewGuid() + "-" + file.FileName);
            await remote.CreateAsync(file.Length);
            await using var stream = file.OpenReadStream();
            await remote.UploadRangeAsync(new HttpRange(0, file.Length), stream);

            return RedirectToAction(nameof(Views_Home_Index));
        }

        // Download contract (stream via server)
        [HttpGet]
        public async Task<IActionResult> DownloadContract(string name)
        {
            var root = _contracts.GetRootDirectoryClient();
            var remote = root.GetFileClient(name);
            if (!await remote.ExistsAsync()) return NotFound();

            var stream = await remote.OpenReadAsync();
            return File(stream, "application/octet-stream", name);
        }

        // Utility: build read SAS for a blob (short-lived)
        private Uri GetBlobReadSas(string blobName, TimeSpan lifetime)
        {
            var blob = _media.GetBlobClient(blobName);

            if (_media.CanGenerateSasUri)
            {
                var sas = new BlobSasBuilder
                {
                    BlobContainerName = _media.Name,
                    BlobName = blobName,
                    Resource = "b",
                    ExpiresOn = DateTimeOffset.UtcNow.Add(lifetime)
                };
                sas.SetPermissions(BlobSasPermissions.Read);

                return blob.GenerateSasUri(sas);
            }
            // Fallback: no SAS creds available -> return non-SAS URI (requires container public access)
            return blob.Uri;
        }
    }
}