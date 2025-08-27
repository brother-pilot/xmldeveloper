using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Xml;
using System.Xml.Xsl;

namespace xmldeveloper.Services
{
    public class XmlConvertor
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
            XMLPrint.PrintToConsole(document);
            return document;
        }

        public XmlDocument XSLTTransform()
        {
            string xmlPath = Path.Combine("Models", "xml", "Data1.xml");
            string xsltPath = Path.Combine("Models", "xslt", "Employees.xsl");
            return this.XSLTTransform(xmlPath, xsltPath);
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

        public XmlDocument AddSumAtrrib(XmlDocument doc)
        {
            XmlElement root = doc.DocumentElement;
            if (root.HasChildNodes)
            {
                foreach (XmlElement e in root.ChildNodes)
                {
                    XmlAttribute nameAttr = doc.CreateAttribute("sum");
                    double sum = 0;
                    foreach (XmlNode salary in e.ChildNodes)
                    {
                        foreach (XmlAttribute a in salary.Attributes)
                        {
                            if (a.Name == "amount")
                            {
                                double amount = 0;
                                double.TryParse(a.Value.Replace('.', ','), out amount);
                                sum += amount;
                            }
                        }   
                    }
                    nameAttr.Value=sum.ToString();
                    var tt = e.Attributes.Append(nameAttr);
                }
            }
            //XMLPrint.PrintToConsole(doc);
            return doc;
        }
    }
}
