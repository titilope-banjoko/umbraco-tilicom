using Examine;

using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Search.Models.Contracts;

namespace Tilicom.Persistence.Services.Search.Models
{
    public class SearchResultValue : ISearchResultValue
    {
        private readonly ISearchResult _searchResult;

        private SearchResultValue(ISearchResult searchResult)
        {
            _searchResult = searchResult.ThrowIfNull();
        }

        public static SearchResultValue Create(ISearchResult searchResult)
            => new(searchResult);

        public string GetValue(string fieldAlias)
            => _searchResult[fieldAlias];
    }
}
