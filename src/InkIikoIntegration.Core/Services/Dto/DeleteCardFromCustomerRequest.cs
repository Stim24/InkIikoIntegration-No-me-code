using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class DeleteCardFromCustomerRequest
    {
        [JsonProperty("customerId")]
        public string CustomerId { get; set; }

        [JsonProperty("cardTrack")]
        public string CardTrack { get; set; }

        [JsonProperty("organizationId")]
        public string OrganizationId { get; set; }
    }
}
