using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Primitives;

using Tilicom.Presentation.SecurityHeaders.Builders;
using Tilicom.Presentation.SecurityHeaders.Contracts;

namespace Tilicom.Presentation.SecurityHeaders
{
    internal sealed class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public SecurityHeadersMiddleware(RequestDelegate next, IWebHostEnvironment webHostEnvironment)
        {
            _next = next;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task InvokeAsync(HttpContext httpContext, IContentSecurityPolicyNonceService nonceService)
        {
            httpContext.Response.Headers.Append("referrer-policy", new StringValues("no-referrer"));
            httpContext.Response.Headers.Append("x-content-type-options", new StringValues("nosniff"));
            httpContext.Response.Headers.Append("x-frame-options", new StringValues("DENY"));
            httpContext.Response.Headers.Append("x-xss-protection", new StringValues("1; mode=block"));
            httpContext.Response.Headers.Append("X-Permitted-Cross-Domain-Policies", new StringValues("none"));
            httpContext.Response.Headers.Append("x-ua-compatible", new StringValues("ie=edge"));

            AddCsp(_webHostEnvironment, httpContext, nonceService);
            AddPermissionsPolicy(httpContext);

            httpContext.Response.Headers.Remove("Server");
            httpContext.Response.Headers.Remove("X-Powered-By");
            httpContext.Response.Headers.Remove("X-Server-Powered-By");
            httpContext.Response.Headers.Remove("X-Powered-CMS");
            httpContext.Response.Headers.Remove("SourceMap");
            httpContext.Response.Headers.Remove("X-SourceMap");
            httpContext.Response.Headers.Remove("X-AspNetMvc-Version");
            httpContext.Response.Headers.Remove("X-AspNet-Version");
            httpContext.Response.Headers.Remove("X-Redirect-By");

            await _next(httpContext);
        }

        private static void AddCsp(
            IWebHostEnvironment webHostEnvironment,
            HttpContext httpContext,
            IContentSecurityPolicyNonceService nonceService
        )
        {
            if (httpContext.Response.Headers.ContainsKey(ContentSecurityPolicyHeaderBuilder.HeaderName)) return;

            string nonce = nonceService.GetNonce();
            var cspBuilder = ContentSecurityPolicyHeaderBuilder
                                .Initialize()
                                .WithSelf("default-src")
                                .WithSelf("script-src")
                                .WithNonce("script-src", nonce)
                                .WithSelf("style-src")
                                .WithNonce("style-src", nonce)
                                .WithSelf("connect-src")
                                .WithNone("object-src")
                                .WithSelf("frame-ancestors")
                                .With("upgrade-insecure-requests")
                                .With("block-all-mixed-content");

            if (webHostEnvironment.IsDevelopment())
            {
                cspBuilder.WithOrigin("script-src", "'unsafe-eval'");
            }

            httpContext
                .Response
                .Headers
                .Append(ContentSecurityPolicyHeaderBuilder.HeaderName, cspBuilder.Build());
        }

        private static void AddPermissionsPolicy(HttpContext httpContext)
        {
            if (httpContext.Response.Headers.ContainsKey(PermissionsPolicySecurityHeaderBuilder.HeaderName)) return;

            var permissionsBuilder = PermissionsPolicySecurityHeaderBuilder
                                        .Initialize()
                                        .WithNone("accelerometer")
                                        .WithNone("ambient-light-sensor")
                                        .WithNone("autoplay")
                                        .WithNone("battery")
                                        .WithNone("camera")
                                        .WithNone("display-capture")
                                        .WithNone("document-domain")
                                        .WithNone("encrypted-media")
                                        .WithNone("execution-while-not-rendered")
                                        .WithNone("execution-while-out-of-viewport")
                                        .WithSelf("geolocation")
                                        .WithNone("gyroscope")
                                        .WithSelf("layout-animations")
                                        .WithSelf("legacy-image-formats")
                                        .WithNone("magnetometer")
                                        .WithNone("microphone")
                                        .WithNone("midi")
                                        .WithNone("navigation-override")
                                        .WithSelf("oversized-images")
                                        .WithNone("payment")
                                        .WithNone("picture-in-picture")
                                        .WithNone("publickey-credentials-get")
                                        .WithNone("speaker-selection")
                                        .WithSelf("sync-xhr")
                                        .WithSelf("unoptimized-images")
                                        .WithSelf("unsized-media")
                                        .WithNone("usb")
                                        .WithNone("screen-wake-lock")
                                        .WithNone("web-share")
                                        .WithNone("xr-spatial-tracking");

            httpContext
                .Response
                .Headers
                .Append(PermissionsPolicySecurityHeaderBuilder.HeaderName, permissionsBuilder.Build());
        }
    }
}
