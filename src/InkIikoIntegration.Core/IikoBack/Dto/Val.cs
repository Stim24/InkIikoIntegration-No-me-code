using System;

using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class Val
    {
        [XmlAttribute("cls")]
        public string Cls { get; set; }

        [XmlTextAttribute]
        public string Value { get; set; }
    }
}
