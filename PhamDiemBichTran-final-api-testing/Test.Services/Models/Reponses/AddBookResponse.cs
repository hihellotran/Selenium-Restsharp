using Newtonsoft.Json;

namespace Test.Services.Models.Responses;

public class AddBookResponse
{
    [JsonProperty("books")]
    public List<BookModel> Books { get; set; }
}