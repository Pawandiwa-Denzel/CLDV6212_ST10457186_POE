using ABCRetailers.Models;
using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers
{
    public class UploadsController : Controller
    {
        private readonly TableClient _tableClient;

        public UploadsController()
        {
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=part1storageaccount;AccountKey=+E9QdVvpERrk/sSoBEqh/Nyw1Brg4teC/N1G5XVEBuWyB8qs/cP63q3xv5AnsTDgTt8aYeYAH8C4+AStdJHhsA==;EndpointSuffix=core.windows.net";
            string tableName = "Uploads";
            _tableClient = new TableClient(connectionString, tableName);
            _tableClient.CreateIfNotExists();
        }

        public IActionResult Index()
        {
            var uploads = _tableClient.Query<Upload>().ToList();
            return View(uploads);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Upload upload)
        {
            upload.PartitionKey = "Upload";
            upload.RowKey = Guid.NewGuid().ToString();
            _tableClient.AddEntity(upload);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(string id)
        {
            var upload = _tableClient.GetEntity<Upload>("Upload", id).Value;
            return View(upload);
        }

        [HttpPost]
        public IActionResult Edit(Upload upload)
        {
            _tableClient.UpdateEntity(upload, ETag.All, TableUpdateMode.Replace);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(string id)
        {
            _tableClient.DeleteEntity("Upload", id);
            return RedirectToAction(nameof(Index));
        }
    }
}
