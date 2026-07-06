using Newtonsoft.Json;
namespace Test.Services.Models
{
    public class BookItem
    {
        [JsonProperty("isbn")]
        public string Isbn { get; set; }

    }
}