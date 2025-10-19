using System.Text.Json;
using System.Text.Json.Nodes;
using Tilicom.Persistence.Services.Search.Models;

namespace Tilicom.Persistence.Services.Search.Converters
{
    internal static class JsonDataTypesConverter
    {
        public static List<JsonFieldDataModel> Deserialize(string jsonData)
        {
            if (string.IsNullOrWhiteSpace(jsonData))
            {
                return new List<JsonFieldDataModel>(0);
            }

            if (string.IsNullOrWhiteSpace(jsonData)) return [];

            var jsonNode = JsonNode.Parse(jsonData);
            if (jsonNode == null) return [];

            return Deserialize(jsonNode);
        }

        public static List<JsonFieldDataModel> Deserialize(JsonNode jsonData)
        {
            if (jsonData is null) return new List<JsonFieldDataModel>(0);

            var isJsonArray = jsonData is JsonArray;
            if (isJsonArray)
            {
                return jsonData.Deserialize<List<JsonFieldDataModel>>(GetOptions()) ?? [];
            }
            if (jsonData is not JsonObject)
            {
                return Deserialize(jsonData.ToString());
            }

            var options = GetOptions();
            if (options == null) return [];
            var result = jsonData.Deserialize<JsonFieldDataModel>(options);
            if (result == null) return [];

            return [result];
        }

        private static JsonSerializerOptions GetOptions()
        {
            return new() { PropertyNameCaseInsensitive = true };
        }
    }
}
