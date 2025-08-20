using xmldeveloper.Services;
using static System.Net.Mime.MediaTypeNames;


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
xc.XSLTTransformToFile(xmlPath, xsltPath,"resultCMD");
Console.WriteLine("XSLT преобразование сделано!");
