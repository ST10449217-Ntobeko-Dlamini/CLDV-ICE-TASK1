using Azure;
using Azure.Data.Tables;

namespace CLDV_Activity1._2_.Models
{
    public class Course:ITableEntity
    {

        public string CourseID { get; set; }
        public string CourseName { get; set; }
        public string InstructorID { get; set; }
        public string PartitionKey { get; set; }
        public string RowKey { get; set ; }
        public DateTimeOffset? Timestamp { get ; set ; }
        public ETag ETag { get ; set ; }
    }


}
