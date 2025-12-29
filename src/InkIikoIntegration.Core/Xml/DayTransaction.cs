using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.Xml
{
    [Serializable]
    [XmlType(AnonymousType = true, Namespace = "http://inkrsk.ru")]
    public class DayTransaction : TransactionBase
    {
        public DayTransaction()
        {
            TransactionType = "shift";
            PaymentMethods = new List<Payment>();
        }
    }
}
