using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Search.Queries.Contracts;

namespace Tilicom.Persistence.Services.Search.Queries
{
    public class GroupedSearchQuery : ISearchQuery
    {
        private readonly ISearchQuery _firstQuery;
        private readonly ISearchQuery _secondQuery;

        public GroupedSearchQuery(ISearchQuery firstQuery, ISearchQuery secondQuery)
        {
            _firstQuery = firstQuery.ThrowIfNull();
            _secondQuery = secondQuery.ThrowIfNull();
        }

        public ISearchQuery AppendQuery(ISearchQuery searchQuery)
            => new GroupedSearchQuery(this, searchQuery);

        public string GetQuery()
            => $"{_firstQuery.GetQuery()} {_secondQuery.GetQuery()}";
    }
}
