using System.Text;

using Umbraco.Extensions;

using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Search.Builders.Interfaces;
using Tilicom.Persistence.Services.Search.Models;

namespace Tilicom.Persistence.Services.Search.Builders
{
    internal sealed class SearchableContentBuilder : IJsonFieldValue, IBuilder<string>
    {
        private readonly StringBuilder _builder;

        private SearchableContentBuilder()
        {
            _builder = new StringBuilder();
        }

        public static IExpectJsonFieldValue Initialize() => new SearchableContentBuilder();

        public IJsonFieldValue WithJsonFieldValue(JsonFieldDataModel value)
        {
            value.ThrowIfNull();

            _ = _builder.TryAppendLine(value.Title);
            _ = _builder.TryAppendLine(value.Text?.StripHtml() ?? string.Empty);
            value.Items.ForEach(item => WithJsonFieldValue(item));
            value.ContentData.ForEach(item => WithJsonFieldValue(item));

            return this;
        }

        public IJsonFieldValue WithJsonFieldsValue(List<JsonFieldDataModel> values)
        {
            values.ThrowIfNull().ForEach(data => WithJsonFieldValue(data));

            return this;
        }

        public IBuilder<string> NoMoreValues() => this;

        public string Build() => _builder.ToString();
    }
}
