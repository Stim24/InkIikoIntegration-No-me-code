using System;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class DateFilter : IncludeValue
    {
        [XmlElement("periodType")]
        public string PeriodType { get; set; }

        [XmlElement("from")]
        public DateElement From { get; set; }

        [XmlElement("to")]
        public DateElement To { get; set; }

        [XmlElement("includeLow")]
        public bool IncludeLow { get; set; }

        [XmlElement("includeHigh")]
        public bool IncludeHigh { get; set; }
    }
}
