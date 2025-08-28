using System.ComponentModel.DataAnnotations;
using Azure;
using Azure.Data.Tables;

namespace ABCRetailers.Models
{
    public class Contract : ITableEntity
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }

        [Required(ErrorMessage = "Contract Name is required")]
        public string ContractName { get; set; }

        [Required(ErrorMessage = "Customer Name is required")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Contract Date is required")]
        public DateTimeOffset ContractDate { get; set; }

        public ETag ETag { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
    }
}
