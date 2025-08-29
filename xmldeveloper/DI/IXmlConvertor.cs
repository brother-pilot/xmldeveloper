using System.Xml;

namespace xmldeveloper.DI
{
    public interface IXMLConvertor
    {
        XmlDocument XSLTTransform(string xmlPath, string xsltPath);
        XmlDocument XMLReader(string xmlPath);
        void XSLTTransformToFile(string xmlPath, string xsltPath, string fileName);
    }
}
