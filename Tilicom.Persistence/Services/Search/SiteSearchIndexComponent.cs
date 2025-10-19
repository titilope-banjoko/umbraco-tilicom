using Examine;

using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Infrastructure.Examine;

using Tilicom.Persistence.Services.Search.Builders;
using Tilicom.Persistence.Services.Search.Configurations;
using Tilicom.Persistence.Services.Search.Extensions;
using Tilicom.Persistence.Services.Search.Indexes;

namespace Tilicom.Persistence.Services.Search
{
    public sealed class SiteSearchIndexComponent : IComponent
    {
        private readonly IExamineManager _examineManager;
        private readonly ILuceneSiteSearchConfiguration _siteSearchConfiguration;
        private SiteSearchIndex? _siteSearchIndex;

        public SiteSearchIndexComponent(IExamineManager examineManager,
            ILuceneSiteSearchConfiguration siteSearchConfiguration)
        {
            _examineManager = examineManager;
            _siteSearchConfiguration = siteSearchConfiguration;
        }

        public void Initialize()
        {
            _ = _examineManager.TryGetIndex(_siteSearchConfiguration.IndexName, out IIndex index);
            _siteSearchIndex = (SiteSearchIndex)index;

            _siteSearchIndex.TransformingIndexValues += SiteSearchIndex_TransformingIndexValues;
        }

        public void Terminate()
        {
            if (_siteSearchIndex != null)
            {
                _siteSearchIndex.TransformingIndexValues -= SiteSearchIndex_TransformingIndexValues;
            }
        }

        private void SiteSearchIndex_TransformingIndexValues(object? sender, IndexingItemEventArgs e)
        {
            if (e.ValueSet.Category != IndexTypes.Content) return;

            var values = e.ValueSet.GetSearchableFieldsValue(_siteSearchConfiguration.SearchFields);

            var combinedFieldsValue = CombinedFieldsContentBuilder
                .Initialize()
                .WithValues(values)
                .NoMoreValues()
                .Build();

            var newValues = e.ValueSet.Values.ToDictionary(v => v.Key, v => (IEnumerable<object>)v.Value);
            newValues.Add(_siteSearchConfiguration.CombinedSearchFieldName, new[] { combinedFieldsValue });
            e.SetValues(newValues);
        }
    }
}
