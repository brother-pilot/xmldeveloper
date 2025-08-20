using xmldeveloper.Services;


var xc = new XmlConvertor();
var dirProject = Directory.GetParent(
                    Directory.GetParent(
                        Directory.GetParent(
                            Directory.GetParent(Directory.GetCurrentDirectory()).ToString())
                        .ToString())
                    .ToString())
                .ToString();
var xmlPath = dirProject+"\\xmldeveloper\\Models\\xml\\Data1.xml";
var xsltPath = dirProject +"\\xmldeveloper\\Models\\xslt\\Employees.xsl";
var rez = xc.XSLTTransform(xmlPath, xsltPath);
Console.WriteLine("XSLT преобразование сделано!");
