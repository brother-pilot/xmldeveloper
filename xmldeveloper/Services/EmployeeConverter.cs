using System.Xml;
using xmldeveloper.DI;
using xmldeveloper.Models;

namespace xmldeveloper.Services
{
    public class EmployeeConverter: IEmployeeConverter
    {
        private IXMLCalculator XMLCalculator { get; }

        public EmployeeConverter(IXMLCalculator c)
        {
            XMLCalculator = c;
        }

        public XmlDocument AddSumAtrrib(XmlDocument doc)
        {
            XmlElement root = doc.DocumentElement;
            if (root.HasChildNodes)
            {
                foreach (XmlElement e in root.ChildNodes)
                {
                    XmlAttribute nameAttr = doc.CreateAttribute("sum");
                    nameAttr.Value = XMLCalculator.CalculateSum(e).ToString();
                    e.Attributes.Append(nameAttr);
                }
            }
            //XMLPrint.PrintToConsole(doc);
            return doc;
        }

        public List<Employee> TransformToCollection(XmlDocument doc)
        {
            List<Employee> collection = new List<Employee>();
            XmlElement root = doc.DocumentElement;
            if (root.HasChildNodes)
            {
                foreach (XmlElement e in root.ChildNodes)
                {
                    decimal sum = 0;
                    decimal.TryParse(e.GetAttribute("sum"), out sum);
                    var sal = new Salary(sum, "sum");
                    var em = new Employee(e.GetAttribute("name"), e.GetAttribute("surname"));
                    em.AddSal(sal);
                    collection.Add(em);
                }
            }
            //XMLPrint.PrintToConsole(doc);
            return collection;
        }
    }
}
