using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    [XmlRoot(ElementName = "args")]
    public class CreateCustomerRequest : RequestBase
    {
        [XmlElement("customer")]
        public Customer Customer { get; set; }
    }
}
