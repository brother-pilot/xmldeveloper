using System.Xml;
using xmldeveloper.DI;

namespace xmldeveloper.Services
{
    public class XMLCalculator: IXMLCalculator
    {
        public decimal CalculateSum(XmlElement e)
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
            return sum;
        }
    }
}
