using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using ABCRetailors.Models;

namespace ABCRetailors.Controllers
{
    public class CustomersController : Controller
    {
        private readonly TableClient _tableClient;

        public CustomersController()
        {
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=part1storageaccount;AccountKey=+E9QdVvpERrk/sSoBEqh/Nyw1Brg4teC/N1G5XVEBuWyB8qs/cP63q3xv5AnsTDgTt8aYeYAH8C4+AStdJHhsA==;EndpointSuffix=core.windows.net";
            string tableName = "Customers";
            _tableClient = new TableClient(connectionString, tableName);
            _tableClient.CreateIfNotExists();
        }

        public IActionResult Index()
        {
            var customers = _tableClient.Query<Customer>().ToList();
            return View(customers);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            Console.WriteLine("Create POST hit!");
            customer.PartitionKey = "Customer";
            customer.RowKey = Guid.NewGuid().ToString();
            _tableClient.AddEntity(customer);
            return RedirectToAction(nameof(Index));
        }




        public IActionResult Edit(string id)
        {
            var customer = _tableClient.GetEntity<Customer>("Customer", id).Value;
            return View(customer);
        }

        [HttpPost]
        public IActionResult Edit(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _tableClient.UpdateEntity(customer, ETag.All, TableUpdateMode.Replace);
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        public IActionResult Delete(string id)
        {
            _tableClient.DeleteEntity("Customer", id);
            return RedirectToAction(nameof(Index));
        }
    }
}
