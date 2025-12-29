using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.Xml
{
    [Serializable]
    [XmlType(AnonymousType = true, Namespace = "http://inkrsk.ru")]
    public class CheqTransaction: TransactionBase
    {
        public CheqTransaction()
        {
            TransactionType = "order";
            PaymentMethods = new List<Payment>();
        }

        [XmlAttribute("date", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string Date { get; set; }

        [XmlAttribute("organizationname", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string OrganizationName { get; set; }

        [XmlAttribute("unitname", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string UnitName { get; set; }

        [XmlAttribute("fiscalchequenumber", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string FiscalChequeNumber { get; set; }

        [XmlAttribute("number", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string Number { get; set; }

        /// <summary>
        /// Номер смены
        /// </summary>
        [XmlAttribute("shift", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string Shift { get; set; }

        [XmlAttribute("cashregistercode", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string CashRegisterCode { get; set; }

        [XmlAttribute("cashregistername", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string СashregisterName { get; set; }

    }
}
