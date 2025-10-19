using Microsoft.AspNetCore.Builder;
using Umbraco.Cms.Web.Common.ApplicationBuilder;
using Tilicom.Presentation.Controllers;

namespace Tilicom.Presentation.Extensions
{
    public static class UmbracoEndpointBuilderContextExtensions
    {
        public static void UseCustomEndpoints(this IUmbracoEndpointBuilderContext umbracoEndpointBuilder)
        {
            _ = umbracoEndpointBuilder
                    .EndpointRouteBuilder
                    .MapControllerRoute(
                        RouteSettings.SitemapXml.Name,
                        RouteSettings.SitemapXml.Path,
                        new
                        {
                            Controller = RouteSettings.SitemapXml.Controller,
                            Action = RouteSettings.SitemapXml.Action
                        });

            _ = umbracoEndpointBuilder
                    .EndpointRouteBuilder
                    .MapControllerRoute(
                        RouteSettings.Robots.Name,
                        RouteSettings.Robots.Path,
                        new
                        {
                            Controller = RouteSettings.Robots.Controller,
                            Action = RouteSettings.Robots.Action
                        });

            _ = umbracoEndpointBuilder
                    .EndpointRouteBuilder
                    .MapControllerRoute(
                        RouteSettings.Error500.Name,
                        RouteSettings.Error500.Path,
                        new
                        {
                            Controller = RouteSettings.Error500.Controller,
                            Action = RouteSettings.Error500.Action
                        });

            _ = umbracoEndpointBuilder
                    .EndpointRouteBuilder
                    .MapControllerRoute(
                        RouteSettings.Error400.Name,
                        RouteSettings.Error400.Path,
                        new
                        {
                            Controller = RouteSettings.Error400.Controller,
                            Action = RouteSettings.Error400.Action
                        });
        }
    }
}
