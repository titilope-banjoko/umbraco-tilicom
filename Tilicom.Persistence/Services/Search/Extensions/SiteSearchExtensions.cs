using Examine;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Services.Contracts;
using Tilicom.Persistence.Services.Search.Models;

namespace Tilicom.Persistence.Services.Search.Extensions
{
    public static class SiteSearchExtensions
    {
        public static string[] GetSearchableFieldsValue(this ValueSet source, string[] searchableFields)
        {
            var values = source.Values;
            var valuesWithKey = values.Where(value => searchableFields.Contains(value.Key));
            var selected = valuesWithKey.SelectMany(value => value.Value.Select(v => v.ToString()));
            return selected.Where(s => s != null).Cast<string>().ToArray();
        }

        public static IEnumerable<SearchResultItem> ToSearchResultItems(
            this IEnumerable<ISearchResult> source,
            INodeService nodeService)
        {
            _ = nodeService.ThrowIfNull();

            return GetItems();

            IEnumerable<SearchResultItem> GetItems()
            {
                if (source is null) yield break;

                foreach (var item in source)
                {
                    var nodeResult = nodeService.GetPage<IPage>(item.GetKey());

                    if (nodeResult == null) continue;

                    yield return new SearchResultItem
                    {
                        Content = nodeResult,
                        SearchResult = SearchResultValue.Create(item)
                    };
                }
            }
        }

        public static Guid GetKey(this ISearchResult searchResult)
        {
            _ = Guid.TryParse(searchResult["__Key"], out Guid key);

            return key;
        }
    }
}
