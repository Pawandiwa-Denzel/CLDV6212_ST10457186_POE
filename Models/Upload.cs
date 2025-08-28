using Azure;
using Azure.Data.Tables;

namespace ABCRetailers.Models
{
    public class Upload : ITableEntity
    {
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public ETag ETag { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
    }
}
