using Newtonsoft.Json;
using System.Collections.Generic;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class OrganizationsResponse
    {
        [JsonProperty("correlationId")]
        public string CorrelationId { get; set; }

        [JsonProperty("organizations")]
        public List<Organization> Organizations { get; set; }
    }
}
