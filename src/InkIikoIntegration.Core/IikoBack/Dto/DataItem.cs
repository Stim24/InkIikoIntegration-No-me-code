using System;
using System.Collections.Generic;

using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class DataItem
    {
        public DataItem()
        {
            Items = new List<object>();
        }

        [XmlElement("k", typeof(string))]
        [XmlElement("v", typeof(Val))]
        public List<object> Items { get; set; }
    }
}
