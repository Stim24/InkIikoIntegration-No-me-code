using System;
using System.Collections.Generic;

using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class GroupByRowField
    {
        public GroupByRowField()
        {
            Items = new List<object>();
        }

        [XmlAttribute("cls")]
        public string Cls { get; set; }

        [XmlElement("i", typeof(string))]
        public List<object> Items { get; set; }
    }
}
