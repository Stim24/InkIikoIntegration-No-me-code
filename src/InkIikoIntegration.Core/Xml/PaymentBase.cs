using System;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.Xml
{
    [Serializable]
    [XmlType(AnonymousType = true, Namespace = "http://inkrsk.ru")]
    [XmlInclude(typeof(TotalPayment))]
    [XmlInclude(typeof(Payment))]
    public class PaymentBase
    {
        private decimal? _amount;
        private decimal? _general;
        private decimal? _produce;

        [XmlIgnore]
        public decimal? Amount
        {
            get => _amount;
            set => _amount = value;
        }

        [XmlAttribute(AttributeName = "amount", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public decimal AmountValue
        {
            get { return _amount.Value; }
            set { _amount = value; }
        }

        [XmlIgnore]
        public bool AmountValueSpecified => _amount.HasValue;

        
        [XmlIgnore]
        public decimal? General
        {
            get => _general;
            set => _general = value;
        }

        [XmlAttribute(AttributeName = "general", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public decimal GeneralValue
        {
            get { return _general.Value; }
            set { _general = value; }
        }

        [XmlIgnore]
        public bool GeneralValueSpecified => _general.HasValue;
        

        [XmlIgnore]
        public decimal? Produce
        {
            get => _produce;
            set => _produce = value;
        }

        [XmlAttribute(AttributeName = "produce", Form = System.Xml.Schema.XmlSchemaForm.Qualified)]
        public decimal ProduceValue
        {
            get { return _produce.Value; }
            set { _produce = value; }
        }

        [XmlIgnore]
        public bool ProduceValueSpecified => _produce.HasValue;
    }
}
