using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class Customer
    {
        [XmlAttribute("eid")]
        public Guid EId { get; set; }

        [XmlElement("id")]
        public Guid Id { get; set; }

        [XmlElement("deleted")]
        public bool Deleted { get; set; }

        [XmlElement("personalDataConsent")]
        public string PersonalDataConsent { get; set; }

        [XmlElement("personalDataStatus")]
        public string PersonalDataStatus { get; set; }

        //[XmlElement("consentDateFrom")]
        //public DateTime ConsentDateFrom { get; set; }

        //[XmlElement("consentDateTo")]
        //public DateTime ConsentDateTo { get; set; }

        [XmlArray(ElementName = "phones")]
        [XmlArrayItem(ElementName = "i")]
        public List<Phone> Phones { get; set; }

        [XmlElement("gender")]
        public string Gender { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }

        [XmlElement("surname")]
        public string Surname { get; set; }

        [XmlElement("cardNumber")]
        public string CardNumber { get; set; }

        [XmlElement("revision")]
        public int Revision { get; set; }

        [XmlElement("iikoBizInfo")]
        public IikoBizInfo iikoBizInfo { get; set; }


    }
}
