using System.Collections.Generic;
using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class GuestCategoriesResponse
    {
        [JsonProperty("guestCategories")]
        public List<GuestCategory> GuestCategories { get; set; }
    }
}
