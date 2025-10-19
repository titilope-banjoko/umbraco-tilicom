using Examine;
using Examine.Lucene;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using System.Collections.Concurrent;

using Umbraco.Cms.Core.Hosting;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Infrastructure.Examine;

using Tilicom.Persistence.Services.Search.Configurations;
using Tilicom.Persistence.Services.Search.ValueTypes;

namespace Tilicom.Persistence.Services.Search.Indexes
{
    public sealed class SiteSearchIndex : UmbracoContentIndex
    {
        public SiteSearchIndex(
            ILoggerFactory loggerFactory,
            string name,
            IOptionsMonitor<LuceneDirectoryIndexOptions> indexOptions,
            IHostingEnvironment hostingEnvironment,
            IRuntimeState runtimeState,
            ILuceneSiteSearchConfiguration siteSearchConfiguration,
            ILocalizationService languageService)
            : base(loggerFactory, name, indexOptions, hostingEnvironment, runtimeState, languageService)
        {
            AddJsonFieldValueType(loggerFactory, name, indexOptions, siteSearchConfiguration);
        }

        private void AddJsonFieldValueType(
            ILoggerFactory loggerFactory,
            string name,
            IOptionsMonitor<LuceneDirectoryIndexOptions> indexOptions,
            ILuceneSiteSearchConfiguration siteSearchConfiguration)
        {
            LuceneDirectoryIndexOptions namedOptions = indexOptions.Get(name);
            if (namedOptions == null)
            {
                throw new InvalidOperationException($"No named {typeof(LuceneDirectoryIndexOptions)} options with name {name}");
            }

            var fieldDefinitions = namedOptions.FieldDefinitions;
            var valueTypeFactories = new ConcurrentDictionary<string, IFieldValueTypeFactory>();
            namedOptions.IndexValueTypesFactory?.ToList().ForEach(valueType => valueTypeFactories.AddOrUpdate(valueType.Key, valueType.Value, (key, value) => valueType.Value));

            var jsonFieldValueTypeFactory = new DelegateFieldValueTypeFactory(field => new JsonValueType(field, loggerFactory));
            _ = valueTypeFactories
                    .AddOrUpdate(
                        JsonValueType.ValueTypeName,
                        jsonFieldValueTypeFactory,
                        (key, value) => jsonFieldValueTypeFactory);

            namedOptions.IndexValueTypesFactory = valueTypeFactories;

            siteSearchConfiguration
                .JsonSearchableFields
                .ToList()
                .ForEach(
                    field => fieldDefinitions.AddOrUpdate(new FieldDefinition(field, JsonValueType.ValueTypeName))
                );

            if (namedOptions.Validator is IContentValueSetValidator contentValueSetValidator)
            {
                PublishedValuesOnly = contentValueSetValidator.PublishedValuesOnly;
            }
        }
    }
}
