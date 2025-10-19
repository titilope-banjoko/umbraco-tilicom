using Microsoft.AspNetCore.Http;

namespace Tilicom.Persistence.Extensions
{
    public static class HttpRequestExtensions
    {
        public static string GetAbsoluteUrl(this HttpRequest httpRequest)
        {
            var schema = httpRequest.Scheme;
            var host = httpRequest.Host.Value;
            var relativeUrl = httpRequest.Path.ToUriComponent();

            return $"{schema}://{host}{relativeUrl}";
        }
    }
}
