using Examine;

using Microsoft.Extensions.DependencyInjection;

using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Infrastructure.Examine;

using Tilicom.Persistence.Services.Search.Contracts;

namespace Tilicom.Persistence.Services.Search.Indexes
{
    public sealed class IndexesComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder)
        {
            var configuration = builder
                                    .Services
                                    .BuildServiceProvider()
                                    .GetRequiredService<ISiteSearchConfiguration>();

            _ = builder
                .Services
                .AddExamineLuceneIndex<SiteSearchIndex, ConfigurationEnabledDirectoryFactory>(configuration.IndexName)
                .ConfigureOptions<IndexOptions.ConfigureIndexOptions>();
        }
    }
}
