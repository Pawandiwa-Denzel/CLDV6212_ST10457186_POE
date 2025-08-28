using ABCRetailors.Models;
using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailors.Controllers
{
    public class ProductsController : Controller
    {
        private readonly TableClient _tableClient;

        public ProductsController()
        {
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=part1storageaccount;AccountKey=+E9QdVvpERrk/sSoBEqh/Nyw1Brg4teC/N1G5XVEBuWyB8qs/cP63q3xv5AnsTDgTt8aYeYAH8C4+AStdJHhsA==;EndpointSuffix=core.windows.net";
            string tableName = "Products";
            _tableClient = new TableClient(connectionString, tableName);
            _tableClient.CreateIfNotExists();
        }

        public IActionResult Index()
        {
            var products = _tableClient.Query<Product>().ToList();
            return View(products);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Product product)
        {
            product.PartitionKey = "Product";
            product.RowKey = Guid.NewGuid().ToString();
            _tableClient.AddEntity(product);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(string id)
        {
            var product = _tableClient.GetEntity<Product>("Product", id).Value;
            return View(product);
        }

        [HttpPost]
        public IActionResult Edit(Product product)
        {
            _tableClient.UpdateEntity(product, ETag.All, TableUpdateMode.Replace);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(string id)
        {
            _tableClient.DeleteEntity("Product", id);
            return RedirectToAction(nameof(Index));
        }
    }
}
