using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Reflection;
using xmldeveloper.Models;
using xmldeveloper.Services;

namespace xmldeveloper.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult XSLT()
        {
            var xc = new XmlConvertor();
            var rezDoc = xc.XSLTTransform();
            rezDoc= EmployeeConverter.AddSumAtrrib(rezDoc);
            List<Employee> collection = EmployeeConverter.TransformToCollection(rezDoc);
            return View(collection);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
