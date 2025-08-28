using System.Xml;
using xmldeveloper.Models;

namespace xmldeveloper.Services
{
    public static class EmployeeConverter
    {
        public static XmlDocument AddSumAtrrib(XmlDocument doc)
        {
            XmlElement root = doc.DocumentElement;
            if (root.HasChildNodes)
            {
                foreach (XmlElement e in root.ChildNodes)
                {
                    XmlAttribute nameAttr = doc.CreateAttribute("sum");
                    nameAttr.Value = CalculateSum(e);
                    e.Attributes.Append(nameAttr);
                }
            }
            //XMLPrint.PrintToConsole(doc);
            return doc;
        }

        private static string CalculateSum(XmlElement e)
        {
            decimal sum = 0;
            foreach (XmlNode salary in e.ChildNodes)
            {
                foreach (XmlAttribute a in salary.Attributes)
                {
                    if (a.Name == "amount")
                    {
                        decimal amount = 0;
                        decimal.TryParse(a.Value.Replace('.', ','), out amount);
                        sum += amount;
                    }
                }
            }
            return sum.ToString();
        }

        public static List<Employee> TransformToCollection(XmlDocument doc)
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
