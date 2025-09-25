using Newtonsoft.Json.Linq;

namespace Framework.Infrastructure.Utilities;

public static class JsonUtilities
{
    public static List<string> ExtractAllKeyValues(this JToken token, string key)
    {
        var textValues = new List<string>();

        if (token.Type == JTokenType.Array)
        {
            foreach (var item in token.Children())
                textValues.AddRange(ExtractAllKeyValues(item, key));
        }
        else if (token.Type == JTokenType.Object)
        {
            foreach (var property in token.Children<JProperty>())
            {
                if (property.Name == key)
                    textValues.Add(property.Value.ToString());

                textValues.AddRange(ExtractAllKeyValues(property.Value, key));
            }
        }
        return textValues;
    }
}