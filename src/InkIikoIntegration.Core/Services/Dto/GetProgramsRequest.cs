using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class GetProgramsRequest
    {
        [JsonProperty("withoutMarketingCampaigns")]
        public bool WithoutMarketingCampaigns { get; set; }

        [JsonProperty("organizationId")]
        public string OrganizationId { get; set; }
    }
}
