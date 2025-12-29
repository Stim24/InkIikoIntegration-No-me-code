using System;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class RequestSimple
    {
        [XmlElement("customersLocalRevision")]
        public int CustomersLocalRevision { get; set; }

        [XmlElement("streetsLocalRevision")]
        public int StreetsLocalRevision { get; set; }
    }

    [Serializable]
    [XmlRoot(ElementName = "args")]
    public class BrdDataRequest
    {
        public BrdDataRequest()
        {
            ClientType = "BACK";
            UseRawEntities0 = true;

            Request = new RequestSimple(){CustomersLocalRevision = -1, StreetsLocalRevision = -1};
        }

        [XmlElement("client-type")]
        public string ClientType { get; set; }

        [XmlElement("enable-warnings")]
        public bool EnableWarnings { get; set; }

        [XmlElement("use-raw-entities")]
        public bool UseRawEntities0 { get; set; }

        [XmlElement("request")]
        public RequestSimple Request { get; set; }
    }
}
