using ABCRetailers.Models;
using Azure;
using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers
{
    public class ContractsController : Controller
    {
        private readonly TableClient _tableClient;

        public ContractsController()
        {
            string connectionString = "DefaultEndpointsProtocol=https;AccountName=part1storageaccount;AccountKey=+E9QdVvpERrk/sSoBEqh/Nyw1Brg4teC/N1G5XVEBuWyB8qs/cP63q3xv5AnsTDgTt8aYeYAH8C4+AStdJHhsA==;EndpointSuffix=core.windows.net";
            string tableName = "Contracts";
            _tableClient = new TableClient(connectionString, tableName);
            _tableClient.CreateIfNotExists();
        }

        public IActionResult Index()
        {
            var contracts = _tableClient.Query<Contract>().ToList();
            return View(contracts);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Contract contract)
        {
            contract.PartitionKey = "Contract";
            contract.RowKey = Guid.NewGuid().ToString();
      
            contract.ContractDate = contract.ContractDate.ToUniversalTime();

            _tableClient.AddEntity(contract);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(string id)
        {
            var contract = _tableClient.GetEntity<Contract>("Contract", id).Value;
            return View(contract);
        }

        [HttpPost]
        public IActionResult Edit(Contract contract)
        {
            contract.ContractDate = contract.ContractDate.ToUniversalTime();
            _tableClient.UpdateEntity(contract, ETag.All, TableUpdateMode.Replace);
            return RedirectToAction("Home");

        }

        public IActionResult Delete(string id)
        {
            _tableClient.DeleteEntity("Contract", id);
            return RedirectToAction("Home");

        }
    }
}
