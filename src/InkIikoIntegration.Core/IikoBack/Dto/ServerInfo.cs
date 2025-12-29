using System;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    [XmlRoot(ElementName = "r")]
    public class ServerInfo
    {
        [XmlElement("version")]
        public string Version { get; set; }
    }
}
