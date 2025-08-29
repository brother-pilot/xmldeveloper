using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.XPath;
using xmldeveloper.DI;
using xmldeveloper.Models;
using xmldeveloper.Services;

namespace xmldeveloper.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IEmployeeConverter _ec;
        private readonly IXMLCalculator _calc;
        private readonly IXMLConvertor _xconv;

        private readonly string xmlPath = Path.Combine("Models", "xml", "Data1.xml");
        private readonly string xsltPath = Path.Combine("Models", "xslt", "Employees.xsl");

        public HomeController(ILogger<HomeController> logger, IEmployeeConverter ec,
            IXMLCalculator calc, IXMLConvertor xc)
        {
            _logger = logger;
            _ec = ec;
            _calc = calc;
            _xconv = xc;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult XSLT()
        {
            var rezDoc = _xconv.XSLTTransform(xmlPath, xsltPath); 
            rezDoc= _ec.AddSumAtrrib(rezDoc);
            List<Employee> collection = _ec.TransformToCollection(rezDoc);
            return View(collection);
        }

        public string ModificateData1()
        {
            var rezDoc = _xconv.XMLReader(xmlPath);
            XmlElement root = rezDoc.DocumentElement;
            decimal sum = _calc.CalculateSum(root);
            root.SetAttribute("sumsalary",sum.ToString());
            rezDoc.Save(xmlPath);
            return "Добавление атрибута sumsalary в файл Data1.xml сделано!";
        }

        public IActionResult AddItemToData1()
        {
            return View(); 
        }


        public IActionResult SaveDataToData1(string name, string surname, string amount, string mount)
        {
            var rezDoc = _xconv.XMLReader(xmlPath);
            //путь попроще
            XPathNavigator navigator = rezDoc.CreateNavigator();
            navigator.MoveToChild("Pay", "");
            navigator.AppendChild($"<item name=\"{name}\" surname=\"{surname}\" amount=\"{amount}\" mount=\"{mount}\" />");
            //путь посложнее
            //XmlElement root = rezDoc.DocumentElement;
            //XmlAttribute attrName = rezDoc.CreateAttribute("name");
            //attrName.Value = name;
            //XmlAttribute attrSurame = rezDoc.CreateAttribute("surname");
            //attrSurame.Value = surname;
            //XmlAttribute attrAmount = rezDoc.CreateAttribute("amount");
            //attrAmount.Value = amount.ToString();
            //XmlAttribute nattrMount = rezDoc.CreateAttribute("mount");
            //nattrMount.Value = mount;
            //var item = new XmlNode();
            //root.AppendChild(item);
            rezDoc.Save(xmlPath);
            return Redirect("~/Home/XSLT");
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
