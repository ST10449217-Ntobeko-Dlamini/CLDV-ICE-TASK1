using Azure;
using Azure.Data.Tables;
using CLDV_Activity1._2_.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLDV_Activity1._2_.Controllers
{
    public class StudentController : Controller
    {
    // https://learn.microsoft.com/en-us/dotnet/api/overview/azure/data.tables-readme?view=azure-dotnet&utm
        private readonly TableServiceClient _tableServiceClient;

        public StudentController(TableServiceClient tableServiceClient)
        {
            _tableServiceClient = tableServiceClient;
        }


        // GET: StudentController
        public IActionResult Index()
        {
            var tableClient = _tableServiceClient.GetTableClient("Students");

            tableClient.CreateIfNotExists();

            var students = tableClient.Query<Student>().ToList();

            return View(students);
        }


        // GET: StudentController/Details
        public IActionResult Details(string partitionKey, string rowKey)
        {
            var tableClient = _tableServiceClient.GetTableClient("Students");

            var student = tableClient
                .GetEntity<Student>(partitionKey, rowKey)
                .Value;

            return View(student);
        }


        // GET: StudentController/Create
        public IActionResult Create()
        {
            return View();
        }


        // POST: StudentController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            try
            {
                var tableClient = _tableServiceClient.GetTableClient("Students");

                tableClient.CreateIfNotExists();


                student.PartitionKey = "Student";
                student.RowKey = Guid.NewGuid().ToString();


                tableClient.AddEntity(student);


                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(student);
            }
        }


        // GET: StudentController/Edit
        public IActionResult Edit(string partitionKey, string rowKey)
        {
            var tableClient = _tableServiceClient.GetTableClient("Students");


            var student = tableClient
                .GetEntity<Student>(partitionKey, rowKey)
                .Value;


            return View(student);
        }



        // POST: StudentController/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Student student)
        {
            try
            {
                var tableClient = _tableServiceClient.GetTableClient("Students");


                tableClient.UpdateEntity(
                    student,
                    ETag.All,
                    TableUpdateMode.Replace
                );


                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(student);
            }
        }



        // GET: StudentController/Delete
        public IActionResult Delete(string partitionKey, string rowKey)
        {
            var tableClient = _tableServiceClient.GetTableClient("Students");


            var student = tableClient
                .GetEntity<Student>(partitionKey, rowKey)
                .Value;


            return View(student);
        }



        // POST: StudentController/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(
            string partitionKey,
            string rowKey)
        {
            try
            {
                var tableClient = _tableServiceClient.GetTableClient("Students");


                tableClient.DeleteEntity(
                    partitionKey,
                    rowKey
                );


                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
