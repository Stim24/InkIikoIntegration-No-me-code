using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class GuestCategory
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
