using System.Xml;
using xmldeveloper.Models;

namespace xmldeveloper.DI
{
    public interface IEmployeeConverter
    {
        XmlDocument AddSumAtrrib(XmlDocument doc);
        List<Employee> TransformToCollection(XmlDocument doc);
    }
}
