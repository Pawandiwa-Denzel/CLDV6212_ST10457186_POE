using ABCRetailers.Models;
using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers
{
    public class OrdersController : Controller
    {
        private readonly TableClient _tableClient;

        public OrdersController()
        {
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=part1storageaccount;AccountKey=+E9QdVvpERrk/sSoBEqh/Nyw1Brg4teC/N1G5XVEBuWyB8qs/cP63q3xv5AnsTDgTt8aYeYAH8C4+AStdJHhsA==;EndpointSuffix=core.windows.net";
            string tableName = "Orders";
            _tableClient = new TableClient(connectionString, tableName);
            _tableClient.CreateIfNotExists();
        }

        public IActionResult Index()
        {
            var orders = _tableClient.Query<Order>().ToList();
            return View(orders);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Order order)
        {
            order.PartitionKey = "Order";
            order.RowKey = Guid.NewGuid().ToString();
            _tableClient.AddEntity(order);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(string id)
        {
            var order = _tableClient.GetEntity<Order>("Order", id).Value;
            return View(order);
        }

        [HttpPost]
        public IActionResult Edit(Order order)
        {
            _tableClient.UpdateEntity(order, ETag.All, TableUpdateMode.Replace);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(string id)
        {
            _tableClient.DeleteEntity("Order", id);
            return RedirectToAction(nameof(Index));
        }
    }
}
