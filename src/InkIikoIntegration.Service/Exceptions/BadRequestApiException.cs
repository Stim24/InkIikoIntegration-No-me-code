using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InkIikoIntegration.Service.Exceptions
{
    public class BadRequestApiException : Exception
    {
        public BadRequestApiException(string message) : base(message)
        {

        }

        public BadRequestApiException(string message, string messageDetail) : base(message)
        {
            MessageDetail = messageDetail;
        }

        public string MessageDetail { get; set; }

        public override string ToString()
        {
            return $"{base.ToString()}, MessageDetail:{MessageDetail} ";
        }
    }
}
