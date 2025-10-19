using Tilicom.Persistence.Services.Search.Extensions;

namespace Tilicom.Persistence.Services.Search.Models
{
    public class SearchTerm
    {
        private SearchTerm(string value)
        {
            Value = value;
        }

        public string Value { get; }

        public static SearchTerm? Create(string? value, out string error)
        {
            value = value?.Trim('\"', '\'');
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(value))
            {
                error = $"The parameter '{nameof(value)}' cannot be null or whitespace.";

                return null;
            }

            if (value.IsHtml())
            {
                error = $"The parameter '{nameof(value)}' has invalid value '{value}'.";
                return null;
            }

            return new SearchTerm(value);
        }
    }
}
