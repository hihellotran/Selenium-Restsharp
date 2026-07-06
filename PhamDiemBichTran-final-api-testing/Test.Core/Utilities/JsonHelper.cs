using System.IO;
using Newtonsoft.Json;
namespace Test.Core.Utilities
{
    public class JsonHelper
    {
        public static T ReadFromJsonFile<T>(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file '{filePath}' was not found.");
            }
            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}