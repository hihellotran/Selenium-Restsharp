using Newtonsoft.Json;

namespace Test.Services.Models.Requests
{
    public class AddBookRequest
    {
        [JsonProperty("userId")]
        public string UserId { get; set; }

        [JsonProperty("collectionOfIsbns")]
        public List<BookItem> CollectionOfIsbns { get; set; }
    }
}