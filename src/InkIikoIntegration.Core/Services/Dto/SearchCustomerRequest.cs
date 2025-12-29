using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class SearchCustomerRequest
    {
        public SearchCustomerRequest()
        {
            Type = "cardTrack";
        }

        [JsonProperty("cardTrack")]
        public string CardTrack { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("organizationId")]
        public string OrganizationId { get; set; }
    }
}
