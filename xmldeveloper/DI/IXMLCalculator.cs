using System.Xml;

namespace xmldeveloper.DI
{
    public interface IXMLCalculator
    {
        decimal CalculateSum(XmlElement e);
    }
}
