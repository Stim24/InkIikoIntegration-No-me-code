using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class SearchCustomerByCardRequest
    {
        public SearchCustomerByCardRequest()
        {
            Type = "cardNumber";
        }

        [JsonProperty("cardNumber")]
        public string CardNumber { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("organizationId")]
        public string OrganizationId { get; set; }
    }
}
