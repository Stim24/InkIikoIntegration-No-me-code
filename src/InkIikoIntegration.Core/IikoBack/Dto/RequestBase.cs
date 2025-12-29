using System;

using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    [XmlRoot(ElementName = "args")]
    public class RequestBase
    {
        public RequestBase()
        {
            ClientType = "BACK";
            UseRawEntities0 = true;
            EnableWarnings = true;
        }

        [XmlElement("entities-version")]
        public int EntitiesVersion { get; set; }

        [XmlElement("client-type")]
        public string ClientType { get; set; }

        [XmlElement("enable-warnings")]
        public bool EnableWarnings { get; set; }

        [XmlElement("use-raw-entities")]
        public bool UseRawEntities0 { get; set; }
    }
}
