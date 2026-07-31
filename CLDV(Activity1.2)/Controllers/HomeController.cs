using Azure.Data.Tables;
using Azure.Storage.Queues;
using CLDV_Activity1._2_.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CLDV_Activity1._2_.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly TableServiceClient _tableServiceClient;
        private readonly QueueServiceClient _queueServiceClient;


        public HomeController(
            ILogger<HomeController> logger,
            TableServiceClient tableServiceClient,
            QueueServiceClient queueServiceClient)
        {
            _logger = logger;
            _tableServiceClient = tableServiceClient;
            _queueServiceClient = queueServiceClient;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Test Azure Storage connections
        public IActionResult StorageTest()
        {
            try
            {
                // Check Tables
                var coursesTable =
                    _tableServiceClient.GetTableClient("Courses");

                var studentsTable =
                    _tableServiceClient.GetTableClient("Students");


                coursesTable.CreateIfNotExists();
                studentsTable.CreateIfNotExists();


                // Check Queue
                var queue =
                    _queueServiceClient.GetQueueClient(
                        "CourseEnrollmentQueue");
                queue.CreateIfNotExists();

                ViewBag.Message =
                    "Azure Table Storage and Queue Storage connected successfully!";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Message =
                    "Azure connection failed: " + ex.Message;

                return View();
            }
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(
                new ErrorViewModel
                {
                    RequestId =
                    Activity.Current?.Id ??
                    HttpContext.TraceIdentifier
                });
        }
    }
}
