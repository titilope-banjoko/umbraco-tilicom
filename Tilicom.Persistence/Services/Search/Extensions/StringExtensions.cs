using System.Text.RegularExpressions;

namespace Tilicom.Persistence.Services.Search.Extensions
{
    public static partial class StringExtensions
    {
        public static string[] SplitByWords(this string source)
            => source?.Split(' ', StringSplitOptions.RemoveEmptyEntries) ?? Array.Empty<string>();

        public static string ToCsv(this IEnumerable<string> source)
            => string.Join(",", source ?? Enumerable.Empty<string>());

        public static bool IsUrl(this string source)
        {
            const string UriSchemePhone = "tel";

            return Uri.TryCreate(source, UriKind.RelativeOrAbsolute, out Uri? result)
                        && (
                            !result.IsAbsoluteUri
                            || result.Scheme == Uri.UriSchemeHttp
                            || result.Scheme == Uri.UriSchemeHttps
                            || result.Scheme == Uri.UriSchemeMailto
                            || result.Scheme == UriSchemePhone
                        );
        }

        public static string ReplaceNewLinesWithLineBreaks(this string source)
            => source?
                    .Replace("\n\r", "<br/>")
                    .Replace("\n", "<br/>")
                    .Replace("\r", "<br/>")
                    ?? string.Empty;

        public static bool IsHtml(this string source)
            => IsHtmlRegex().IsMatch(source);

        [GeneratedRegex("<(.|\\n)*?>")]
        private static partial Regex IsHtmlRegex();
    }
}
