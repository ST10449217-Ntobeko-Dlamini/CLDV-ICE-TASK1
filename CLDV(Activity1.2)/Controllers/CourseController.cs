using Azure;
using Azure.Data.Tables;
using CLDV_Activity1._2_.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLDV_Activity1._2_.Controllers
{
    public class CourseController : Controller
    {
    // https://learn.microsoft.com/en-us/dotnet/api/overview/azure/data.tables-readme?view=azure-dotnet&utm
        private readonly TableServiceClient _tableServiceClient;
        public CourseController(TableServiceClient tableServiceClient)
        {
            _tableServiceClient = tableServiceClient;
        }

        // GET: CourseController
        public IActionResult Index()
        {
            var tableClient = _tableServiceClient.GetTableClient("Courses");
            tableClient.CreateIfNotExists();

            var courses = tableClient
                .Query<Course>()
                .ToList();

            return View(courses);
        }

        // GET: CourseController/Details
        public IActionResult Details(string partitionKey, string rowKey)
        {
            var tableClient = _tableServiceClient.GetTableClient("Courses");
            try
            {
                var course = tableClient
                    .GetEntity<Course>(partitionKey, rowKey)
                    .Value;
                return View(course);
            }
            catch
            {
                return NotFound();
            }
        }

        // GET: CourseController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CourseController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Course course)
        {
            try
            {
                var tableClient = _tableServiceClient.GetTableClient("Courses");
                tableClient.CreateIfNotExists();


                course.PartitionKey = "Course";
                course.RowKey = Guid.NewGuid().ToString();


                tableClient.AddEntity(course);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(course);
            }
        }

        // GET: CourseController/Edit
        public IActionResult Edit(string partitionKey, string rowKey)
        {
            var tableClient = _tableServiceClient.GetTableClient("Courses");
            var course = tableClient
                .GetEntity<Course>(partitionKey, rowKey)
                .Value;
            return View(course);
        }

        // POST: CourseController/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Course course)
        {
            try
            {
                var tableClient = _tableServiceClient.GetTableClient("Courses");
                tableClient.UpdateEntity(
                    course,
                    ETag.All,
                    TableUpdateMode.Replace
                );
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(course);
            }
        }

        // GET: CourseController/Delete
        public IActionResult Delete(string partitionKey, string rowKey)
        {
            var tableClient = _tableServiceClient.GetTableClient("Courses");


            var course = tableClient
                .GetEntity<Course>(partitionKey, rowKey)
                .Value;


            return View(course);
        }

        // POST: CourseController/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(
            string partitionKey,
            string rowKey)
        {
            try
            {
                var tableClient = _tableServiceClient.GetTableClient("Courses");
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
