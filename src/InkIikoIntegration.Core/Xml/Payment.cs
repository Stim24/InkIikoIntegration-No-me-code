using System;
using System.Xml.Serialization;


namespace InkIikoIntegration.Core.Xml
{
    [Serializable]
    [XmlType(AnonymousType = true, Namespace = "http://inkrsk.ru")]
    public class Payment : PaymentBase
    {
        [XmlAttribute(AttributeName = "code", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string TypeCode { get; set; }
        
        [XmlAttribute(AttributeName = "name", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public string TypeName { get; set; }

    }
}
