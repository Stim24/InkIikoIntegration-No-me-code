using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace InkIikoIntegration.Core.Services.Dto
{


    [JsonObject]
    public class CustomerRequest
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("phone")]
        public string Phone { get; set; }

        [JsonProperty("cardTrack")]
        public string CardTrack { get; set; }

        [JsonProperty("cardNumber")]
        public string CardNumber { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("middleName")]
        public string MiddleName { get; set; }

        [JsonProperty("surName")]
        public string SurName { get; set; }

        [JsonProperty("birthday")]
        public string Birthday { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("sex")]
        public int Sex { get; set; }

        [JsonProperty("consentStatus")]
        public int ConsentStatus { get; set; }

        [JsonProperty("shouldReceivePromoActionsInfo")]
        public bool ShouldReceivePromoActionsInfo { get; set; }

        [JsonProperty("referrerId")]
        public string ReferrerId { get; set; }
        
        [JsonProperty("userData")]
        public string UserData { get; set; }

        [JsonProperty("organizationId")]
        public string OrganizationId { get; set; }
    }

}
