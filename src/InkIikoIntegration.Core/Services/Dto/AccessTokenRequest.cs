using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class AccessTokenRequest
    {
        [JsonProperty("apiLogin")]
        public string ApiLogin { get; set; }
    }
}
