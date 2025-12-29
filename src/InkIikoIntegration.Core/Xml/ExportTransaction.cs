using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.Xml
{
    [Serializable]
    [XmlType(AnonymousType = true, Namespace = "http://inkrsk.ru")]
    [XmlRoot(Namespace = "http://inkrsk.ru", IsNullable = false)]
    public class ExportTransaction
    {

        [XmlAttribute(AttributeName = "exporttime", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public DateTime ExportTime { get; set; }

        [XmlElement("Transaction")]
        public List<TransactionBase>  Transactions { get; set; }

    }

}
