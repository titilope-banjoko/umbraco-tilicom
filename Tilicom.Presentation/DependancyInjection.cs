using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System.IO.Abstractions;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Web.Common.Routing;
using Tilicom.Persistence.Robots;
using Tilicom.Presentation.Attributes;
using Tilicom.Presentation.Controllers;
using Tilicom.Presentation.Extensions;
using Tilicom.Presentation.SecurityHeaders;
using Tilicom.Presentation.SecurityHeaders.Configurations;
using Tilicom.Presentation.SecurityHeaders.Contracts;

namespace Tilicom.Presentation
{
    public static class DependencyInjection
    {
        public static IUmbracoBuilder AddPresentation(this IUmbracoBuilder builder)
        {
            _ = builder.Services.AddPresentation();

            return builder;
        }

        public static IServiceCollection AddPresentation(this IServiceCollection services)
            => services
                .AddConfiguration()
                .AddSingleton<IFileSystem, FileSystem>()
                .AddTransient<RobotsTxtContentContext>()
                .AddScoped<ExternalRedirectAttribute>()
                .AddScoped<IContentSecurityPolicyNonceService, ContentSecurityPolicyNonceService>()
                .AddWebMarkupMin()
                .AddHsts(options =>
                {
                    options.Preload = true;
                    options.IncludeSubDomains = true;
                    options.MaxAge = TimeSpan.FromDays(365);
                });

        private static IServiceCollection AddConfiguration(this IServiceCollection services)
            => services
                .AddSingleton<ISecurityHeadersConfiguration, SecurityHeadersConfiguration>()
                .Configure<UmbracoRequestOptions>(options =>
                {
                    options.HandleAsServerSideRequest = httpRequest => httpRequest.Path.StartsWithSegments($"/{RouteSettings.Robots.Path}");
                });
    }
}
