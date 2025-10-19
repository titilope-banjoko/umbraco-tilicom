using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

using System.IO.Compression;

using WebMarkupMin.AspNet.Common.Compressors;
using WebMarkupMin.AspNet.Common.UrlMatchers;
using WebMarkupMin.AspNetCore8;
using WebMarkupMin.Core;

namespace Tilicom.Presentation.Extensions
{
    public static class WebMarkupMinConfigurationExtensions
    {
        public static IServiceCollection AddWebMarkupMin(this IServiceCollection services)
        {
            _ = services
                    .AddWebMarkupMin(options =>
                    {
                        options.AllowMinificationInDevelopmentEnvironment = true;
                        options.AllowCompressionInDevelopmentEnvironment = true;
                        options.DisablePoweredByHttpHeaders = true;
                    })
                    .AddHtmlMinification(options =>
                    {
                        HtmlMinificationSettings settings = options.MinificationSettings;
                        settings.RemoveRedundantAttributes = true;
                        settings.RemoveHtmlComments = true;
                        options.ExcludedPages = new List<IUrlMatcher>
                        {
                            new WildcardUrlMatcher("/umbraco*"),
                            new WildcardUrlMatcher("/App_Plugins/*")
                        };
                    })
                    .AddHttpCompression(options =>
                    {
                        options.CompressorFactories = new List<ICompressorFactory>
                        {
                            new BuiltInBrotliCompressorFactory(new BuiltInBrotliCompressionSettings
                            {
                                Level = CompressionLevel.Fastest
                            }),
                            new DeflateCompressorFactory(new DeflateCompressionSettings
                            {
                                Level = CompressionLevel.Fastest
                            }),
                            new GZipCompressorFactory(new GZipCompressionSettings
                            {
                                Level = CompressionLevel.Fastest
                            })
                        };
                    });

            return services;
        }

        public static IApplicationBuilder UseWebMarkupMin(this IApplicationBuilder applicationBuilder)
        {
            return BuilderExtensions.UseWebMarkupMin(applicationBuilder);
        }
    }
}
