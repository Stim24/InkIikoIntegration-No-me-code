using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class BrdDataResponse
    {
        [XmlArray(ElementName = "customers")]
        [XmlArrayItem(ElementName = "i")]
        public List<Customer> Customers { get; set; }
    }
}
