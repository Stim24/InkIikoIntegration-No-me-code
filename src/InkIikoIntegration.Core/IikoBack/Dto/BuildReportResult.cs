using System;
using System.Collections.Generic;

using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    [XmlRoot("returnValue")]

    public class BuildReportResult
    {
        [XmlArray(ElementName = "data")]
        [XmlArrayItem(ElementName = "i")]
        public List<DataItem> Data { get; set; }
    }
}
