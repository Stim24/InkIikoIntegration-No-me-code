using System;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class Phone
    {
        [XmlElement("phoneNumber")]
        public string PhoneNumber { get; set; }

        [XmlElement("isMain")]
        public bool IsMain { get; set; }
    }
}
