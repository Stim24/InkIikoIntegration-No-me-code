using Newtonsoft.Json;


namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class SearchCustomerByPhoneRequest
    {
        public SearchCustomerByPhoneRequest()
        {
            Type = "phone";
        }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("organizationId")]
        public string OrganizationId { get; set; }
    }
}
    