using System;
using System.Xml.Serialization;


namespace InkIikoIntegration.Core.IikoBack.Dto
{
    [Serializable]
    public class GetCustomerByIdRequest : BrdDataRequest
    {
        [XmlElement("customerId")]
        public Guid CustomerId { get; set; }
    }
}
