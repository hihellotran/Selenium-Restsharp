using Newtonsoft.Json;

namespace Test.Services.Models;

public class BookModel
{
    [JsonProperty("isbn")]
    public string Isbn { get; set; }

    [JsonProperty("title")]
    public string Title { get; set; }

    [JsonProperty("subTitle")]
    public string Subtitle { get; set; }

    [JsonProperty("author")]
    public string Author { get; set; }

    [JsonProperty("publish_date")]
    public DateTime PublishDate { get; set; }

    [JsonProperty("publisher")]
    public string Publisher { get; set; }

    [JsonProperty("pages")]
    public int Pages { get; set; }

    [JsonProperty("description")]
    public string Description { get; set; }

    [JsonProperty("website")]
    public string Website { get; set; }

    public static BookModel FromJson(string filePath)
    {
        var json = File.ReadAllText(filePath);
        return JsonConvert.DeserializeObject<BookModel>(json);
    }
}