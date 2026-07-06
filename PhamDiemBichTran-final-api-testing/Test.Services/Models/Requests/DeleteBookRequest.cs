using Newtonsoft.Json;

namespace Test.Services.Models.Requests;

public class DeleteBookRequest
{
    [JsonProperty("isbn")]
    public string Isbn { get; set; }

    [JsonProperty("userId")]
    public string UserId { get; set; }
}