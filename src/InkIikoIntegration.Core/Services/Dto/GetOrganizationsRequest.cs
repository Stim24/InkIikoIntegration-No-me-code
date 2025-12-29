using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class GetOrganizationsRequest
    {
        [JsonProperty("returnAdditionalInfo")]
        public bool ReturnAdditionalInfo { get; set; }

        [JsonProperty("includeDisabled")]
        public bool IncludeDisabled { get; set; }
    }
}
