using Newtonsoft.Json;
namespace Test.Services.Models.Requests
{
    public class GenerateTokenRequest
    {
        [JsonProperty("userName")]
        public string UserName { get; set; }
       
        [JsonProperty("password")]
        public string Password { get; set; }
    }
}