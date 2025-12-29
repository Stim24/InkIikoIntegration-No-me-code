using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{
    [JsonObject]
    public class Card
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("track")]
        public string Track { get; set; }

        [JsonProperty("number")]
        public string Number { get; set; }

        public override string ToString()
        {
            return $"Информация о карте =>{System.Environment.NewLine}" +
                   $"Id:{Id}{System.Environment.NewLine}" +
                   $"Track:{Track}{System.Environment.NewLine}" +
                   $"Number:{Number}{System.Environment.NewLine}" 
                   ;

        }
    }
}
