using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class OrganizationRequest
    {
        [JsonProperty("organizationId")]
        public string OrganizationId { get; set; }
    }
}
