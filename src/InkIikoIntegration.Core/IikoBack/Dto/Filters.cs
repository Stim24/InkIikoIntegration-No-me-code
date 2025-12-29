using System;
using System.Collections.Generic;

using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class Filters
    {
        public Filters()
        {
            Items = new List<object>();
        }

        [XmlElement("k", typeof(string))]
        [XmlElement("v", typeof(DateFilter))]
        public List<object> Items { get; set; }
    }
}
