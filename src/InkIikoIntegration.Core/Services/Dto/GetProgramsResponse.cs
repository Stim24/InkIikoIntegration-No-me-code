using System.Collections.Generic;
using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class Program
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    [JsonObject]
    public class ProgramResponse
    {
        [JsonProperty("Programs")]
        public List<Program> Programs { get; set; }
    }
}
