using Umbraco.Cms.Infrastructure.Examine;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Search.Configurations;
using Tilicom.Persistence.Services.Search.Indexes;

namespace Tilicom.Services.Search.Indexes
{
    public class IndexConfig : IIndexConfig
    {
        private readonly ILuceneSiteSearchConfiguration _siteSearchConfiguration;

        //TODO This needs to be updated once Umbraco fixes the following issue:
        // https://github.com/umbraco/Umbraco-CMS/issues/12887
        public IndexConfig(ILuceneSiteSearchConfiguration siteSearchConfiguration)
        {
            _siteSearchConfiguration = siteSearchConfiguration.ThrowIfNull();
        }

        public IContentValueSetValidator GetContentValueSetValidator()
        {
            const bool publishedValuesOnly = true;
            int? parentId = null;
            IEnumerable<string> includeItemTypes = _siteSearchConfiguration.SearchableDocumentTypes;
            IEnumerable<string> excludeItemTypes = Enumerable.Empty<string>();

            // Note: supportProtectedContent will always be true
            return new ContentValueSetValidator(
                publishedValuesOnly,
                parentId,
                includeItemTypes,
                excludeItemTypes);
        }
    }
}
