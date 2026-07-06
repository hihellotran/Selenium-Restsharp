using Newtonsoft.Json;

namespace Test.Services.Models.Requests;

public class ReplaceBookRequest
{
    [JsonProperty("userId")]
    public string UserId { get; set; }

    [JsonProperty("isbn")]
    public string Isbn { get; set; }
}