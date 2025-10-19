using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Extensions;
using Tilicom.Persistence.Services.Search.Configurations;
using Tilicom.Persistence.Services.Search.Contracts;
using Tilicom.Persistence.Services.Search.Factories;
using Tilicom.Persistence.Services.Search.Factories.Contracts;
using Tilicom.Persistence.Services.Search.Indexes;
using Tilicom.Services.Search.Indexes;

namespace Tilicom.Persistence.Services.Search
{
    public static class DependencyInjection
    {
        public static IUmbracoBuilder AddSearch(this IUmbracoBuilder builder)
        {
            _ = builder.Services.AddSearch();

            builder.Services.AddUnique<IIndexConfig, IndexConfig>();

            return builder;
        }

        private static IServiceCollection AddSearch(this IServiceCollection services)
        {
            return services
                .AddConfiguration()
                .AddTransient<ISearchResultsPerPageViewModelFactory, SearchResultsPerPageViewModelFactory>()
                .AddTransient<ISearchHighlightService, SearchHighlightService>()
                .AddTransient<ISiteSearchService, SiteSearchService>();
        }

        private static IServiceCollection AddConfiguration(this IServiceCollection services)
        {
            return services
                .AddSingleton<ILuceneSiteSearchConfiguration, LuceneSiteSearchConfiguration>()
                .AddSingleton<ISiteSearchConfiguration, LuceneSiteSearchConfiguration>();
        }
    }
}
