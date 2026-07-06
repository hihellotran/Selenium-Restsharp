using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Schema;

namespace Test.Core.Utilities;

public static class JsonSchemaValidator
{
    public static bool IsValid(string json, string schemaPath)
    {
        var schemaJson = File.ReadAllText(schemaPath);

        var schema = JSchema.Parse(schemaJson);

        var jObject = JObject.Parse(json);

        return jObject.IsValid(schema);
    }
}