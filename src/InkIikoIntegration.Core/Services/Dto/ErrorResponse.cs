using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class ErrorResponse
    {

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

  
}
