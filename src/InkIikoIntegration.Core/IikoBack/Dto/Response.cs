using System;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    [XmlRoot(ElementName = "result")]
    public class Response<T>
    {
        [XmlElement("success")]
        public bool Success { get; set; }

        [XmlElement("returnValue")]
        public T Value { get; set; }

        [XmlElement("errorString")]
        public string ErrorString { get; set; }
    }
}
