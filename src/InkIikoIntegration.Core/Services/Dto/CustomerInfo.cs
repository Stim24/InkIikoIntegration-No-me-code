using System.Collections.Generic;
using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{

    [JsonObject]
    public class CustomerInfo
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("middleName")]
        public string MiddleName { get; set; }

        [JsonProperty("surName")]
        public string SurName { get; set; }

        [JsonProperty("cards")]
        public List<Card> Cards { get; set; }

        [JsonProperty("categories")]
        public List<Category> Categories { get; set; }

        [JsonProperty("userData")]
        public string UserData { get; set; }

        [JsonProperty("isDeleted")]
        public bool? IsDeleted { get; set; }
    }
}
