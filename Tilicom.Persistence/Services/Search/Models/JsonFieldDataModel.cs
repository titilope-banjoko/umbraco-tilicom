using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

using Tilicom.Persistence.Services.Search.Converters;

namespace Tilicom.Persistence.Services.Search.Models
{
    internal class JsonFieldDataModel
    {
        public JsonFieldDataModel()
        {
            Title = string.Empty;
            Text = string.Empty;
        }

        public string Title { get; set; }

        public string Text { get; set; }

        [JsonIgnore]
        public List<JsonFieldDataModel> Items => GetData(ItemsRawValue);

        [JsonIgnore]
        public List<JsonFieldDataModel> ContentData => GetData(ContentDataRawValue);

        [JsonPropertyName("items")]
        public JsonNode? ItemsRawValue { get; set; }

        [JsonPropertyName("contentData")]
        public JsonNode? ContentDataRawValue { get; set; }

        private static List<JsonFieldDataModel> GetData(JsonNode? jsonData)
        {
            if (jsonData == null) return [];

            return JsonDataTypesConverter.Deserialize(jsonData);
        }
    }
}
