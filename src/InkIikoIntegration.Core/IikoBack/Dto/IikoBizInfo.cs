using System;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class IikoBizInfo
    {
        [XmlElement("iikoNetId")]
        public string IikoNetId { get; set; }
    }
}
