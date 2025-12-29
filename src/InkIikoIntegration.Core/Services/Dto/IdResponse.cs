using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class IdResponse
    {
        [JsonProperty("id")]
        public string Id { get; set; }
    }
}
