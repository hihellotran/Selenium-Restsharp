using Newtonsoft.Json;

namespace Test.Services.Models.Responses;

public class UserResponse
{
    [JsonProperty("userId")]
    public string UserId { get; set; }

    [JsonProperty("username")]
    public string Username { get; set; }

    [JsonProperty("books")]
    public List<BookModel> Books { get; set; }
}