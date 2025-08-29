using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Xml;
using System.Xml.Xsl;
using xmldeveloper.DI;

namespace xmldeveloper.Services
{
    public class XmlConvertor: IXmlConvertor
    {
        public XmlDocument XSLTTransform(string xmlPath, string xsltPath)
        {
            var document = new XmlDocument();
            XslCompiledTransform xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);

            using (XmlReader reader = XmlReader.Create(xmlPath))
            using (Stream ms = new MemoryStream())
            using (XmlWriter writer = XmlWriter.Create(ms))
            {
                xslt.Transform(reader, writer);
                ms.Position = 0;
                document.Load(ms);
            }
            //XMLPrint.PrintToConsole(document);
            return document;
        }

        public XmlDocument XMLReader(string xmlPath)
        {
            var document = new XmlDocument();
            using (XmlReader reader = XmlReader.Create(xmlPath))
            {
                document.Load(reader);
            }
            //XMLPrint.PrintToConsole(document);
            return document;
        }

        public void XSLTTransformToFile(string xmlPath, string xsltPath, string fileName)
        {
            var document = new XmlDocument();
            XslCompiledTransform xslt = new XslCompiledTransform();
            xslt.Load(xsltPath);
            using (XmlReader reader = XmlReader.Create(xmlPath))
            using (XmlWriter writer = XmlWriter.Create(fileName, xslt.OutputSettings)) // учитывает настройки вывода
            {
                xslt.Transform(reader, writer);
            }
        }

       
    }
}
