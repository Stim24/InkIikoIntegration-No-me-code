using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    public class IncludeValue
    {
        [XmlAttribute("cls")]
        public string Cls { get; set; }



        [XmlArray(ElementName = "values")]
        [XmlArrayItem("i", typeof(DateElement))]
        //[XmlElement("i", typeof(DateElement))]
        public List<object> Values { get; set; }

    }
}
