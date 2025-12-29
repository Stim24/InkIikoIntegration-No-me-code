using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    public class DateElement
    {
        [XmlAttribute("cls")]
        public string Cls { get; set; }

        [XmlTextAttribute]
        public string Value { get; set; }
    }
}
