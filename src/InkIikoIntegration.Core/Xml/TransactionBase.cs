using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.Xml
{
    [Serializable]
    [XmlType(AnonymousType = true, Namespace = "http://inkrsk.ru")]
    [XmlInclude(typeof(DayTransaction))]
    [XmlInclude(typeof(CheqTransaction))]
    public class TransactionBase
    {

        [XmlAttribute("guidtrans", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string GuidTrans { get; set; }

        [XmlAttribute("transactiontype", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string TransactionType { get; set; }

        [XmlAttribute("status", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public int Status { get; set; }


        /// <summary>
        /// ФИО сотрудника
        /// </summary>
        [XmlAttributeAttribute("clientname", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string ClientName { get; set; }

        /// <summary>
        /// Карта
        /// </summary>
        [XmlAttributeAttribute("clientcard", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string ClientCard { get; set; }

        /// <summary>
        /// Табельный номер сотрудника
        /// </summary>
        [XmlAttributeAttribute("clientcode", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string ClientCode { get; set; }


        /// <summary>
        /// GUID сотрудника
        /// </summary>
        [XmlAttribute("guidINK", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string GuidINK { get; set; }


        [XmlAttribute("ogrn", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string Ogrn { get; set; }


        [XmlArrayItem("Payment", IsNullable = false)]
        //[XmlElement("Payment")]
        public List<Payment> PaymentMethods { get; set; }

    }
}
