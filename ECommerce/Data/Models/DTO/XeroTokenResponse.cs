using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace ECommerce.Data.Models.DTO
{
    public class XeroTokenResponse
    {
        [JsonProperty("access_token")]
        public string accesstoken {  get; set; } = string.Empty;

        [JsonProperty("refresh_token")]
        public string refreshtoken {  get; set; }  = string.Empty;

        [JsonProperty("expires_in")]
        public int expires_in { get; set; }

        [JsonProperty("token_type")]
        public string tokentype { get; set; } = string.Empty;

        [JsonProperty("scope")]
        public string scope { get; set; } = string.Empty;
    }
}
