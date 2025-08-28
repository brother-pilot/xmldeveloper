using System.Xml;
using xmldeveloper.Models;

namespace xmldeveloper.Services
{
    public static class XMLPrint
    {
        public static void PrintToConsole(XmlDocument xmlDoc) 
        {
            var settings = new XmlWriterSettings { Indent = true, IndentChars = "  " };
            using (var sw = new StringWriter())
            using (var xw = XmlWriter.Create(sw, settings))
            {
                xmlDoc.Save(xw);
                Console.WriteLine(sw.ToString());
                Console.WriteLine(new string('-', 20));
            }
        }

        
    }
}
