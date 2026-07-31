using Azure;
using Azure.Data.Tables;

namespace CLDV_Activity1._2_.Models
{
    public class Student:ITableEntity
    {
        public string StudentID { get; set; }
          public string StudentName { get; set; }
        public string PartitionKey { get ; set ; }
        public string RowKey { get ; set ; }
        public DateTimeOffset? Timestamp { get ; set ; }
        public ETag ETag { get ; set ; }
    }
}
