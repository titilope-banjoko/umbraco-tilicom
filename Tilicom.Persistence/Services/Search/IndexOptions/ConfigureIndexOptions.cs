using Examine.Lucene;
using Lucene.Net.Index;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Configuration.Models;
using Umbraco.Cms.Infrastructure.Examine;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Search.Configurations;
using Tilicom.Persistence.Services.Search.Indexes;

namespace Tilicom.Persistence.Services.Search.IndexOptions
{
    public sealed class ConfigureIndexOptions : IConfigureNamedOptions<LuceneDirectoryIndexOptions>
    {
        private readonly IIndexConfig _indexConfig;
        private readonly IndexCreatorSettings _settings;
        private readonly ILuceneSiteSearchConfiguration _luceneSiteSearchConfiguration;

        public ConfigureIndexOptions(
            IIndexConfig indexConfig,
            IOptions<IndexCreatorSettings> settings,
            ILuceneSiteSearchConfiguration luceneSiteSearchConfiguration)
        {
            _indexConfig = indexConfig.ThrowIfNull();
            _settings = settings.Value.ThrowIfNull();
            _luceneSiteSearchConfiguration = luceneSiteSearchConfiguration.ThrowIfNull();
        }

        public void Configure(string? name, LuceneDirectoryIndexOptions options)
        {
            switch (name)
            {
                case LuceneSiteSearchConfiguration.IndexNameStatic:
                    options.Analyzer = _luceneSiteSearchConfiguration.Analyzer;
                    options.Validator = _indexConfig.GetContentValueSetValidator();
                    options.FieldDefinitions = new UmbracoFieldDefinitionCollection();
                    break;
            }

            options.UnlockIndex = true;

            if (_settings.LuceneDirectoryFactory == LuceneDirectoryFactory.SyncedTempFileSystemDirectoryFactory)
            {
                // if this directory factory is enabled then a snapshot deletion policy is required
                options.IndexDeletionPolicy = new SnapshotDeletionPolicy(new KeepOnlyLastCommitDeletionPolicy());
            }
        }

        public void Configure(LuceneDirectoryIndexOptions options)
            => throw new NotImplementedException("This is never called and is just part of the interface");
    }
}
