using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class UserWalletIdResponse
    {
        [JsonProperty("userWalletId")]
        public string UserWalletId { get; set; }
    }
}
