using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Search.Extensions;
using Tilicom.Persistence.Services.Search.Models;
using Tilicom.Persistence.Services.Search.Queries.Contracts;

namespace Tilicom.Persistence.Services.Search.Queries
{
    public class HighlightedFieldQuery : ISearchQuery
    {
        private readonly SearchTerm _searchTerm;
        private readonly string _fieldName;

        public HighlightedFieldQuery(SearchTerm searchTerm, string fieldName)
        {
            _searchTerm = searchTerm;
            _fieldName = fieldName.ThrowIfNullOrWhiteSpace();
        }

        public ISearchQuery AppendQuery(ISearchQuery searchQuery)
            => new GroupedSearchQuery(this, searchQuery);

        public string GetQuery()
        {
            var allWordsQuery = $"{_fieldName}:{_searchTerm.Value}";
            var byWordsQuery = GetQueryByWords(_searchTerm, _fieldName);

            return $"+({allWordsQuery} {byWordsQuery})";
        }

        private static string GetQueryByWords(SearchTerm searchTerm, string field)
        {
            var words = searchTerm.Value.SplitByWords();

            const int minimumWordsCount = 2;
            if (words.Length < minimumWordsCount) return string.Empty;

            var wordsQuery = words.Select(word => $"{field}:{word}");

            return string.Join(" ", wordsQuery);
        }
    }
}
