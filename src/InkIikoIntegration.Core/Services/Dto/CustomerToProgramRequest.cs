using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class CustomerToProgramRequest
    {
        [JsonProperty("customerId")]
        public string CustomerId { get; set; }

        [JsonProperty("programId")]
        public string ProgramId { get; set; }

        [JsonProperty("organizationId")]
        public string OrganizationId { get; set; }
    }
}
