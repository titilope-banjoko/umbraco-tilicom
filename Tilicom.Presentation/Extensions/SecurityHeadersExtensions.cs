using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Hosting;
using Tilicom.Presentation.SecurityHeaders;

namespace Tilicom.Presentation.Extensions
{
    public static class SecurityHeadersExtensions
    {
        public static IApplicationBuilder UseSecurityHeaders(
            this IApplicationBuilder builder,
            IWebHostEnvironment env)
        {
            if (env.IsProduction())
            {
                builder.UseMiddleware<HstsMiddleware>(new HstsOptions
                {
                    IncludeSubDomains = true
                });
            }

            return builder
                    .UseWhen(
                        httpContext => IsAllowedRequest(httpContext.Request),
                        builder => builder.UseMiddleware<SecurityHeadersMiddleware>());
        }

        private static bool IsAllowedRequest(HttpRequest httpRequest)
            => httpRequest.Path.StartsWithSegments("/umbraco/surface")
                || httpRequest.Path.StartsWithSegments("/umbraco/api")
                || !httpRequest.Path.StartsWithSegments("/umbraco")
                && !httpRequest.Path.StartsWithSegments("/install");
    }
}
