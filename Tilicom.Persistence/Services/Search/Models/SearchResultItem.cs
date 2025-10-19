using Tilicom.Persistence.Models;
using Tilicom.Persistence.Services.Search.Models.Contracts;

namespace Tilicom.Persistence.Services.Search.Models
{
    public class SearchResultItem
    {
        public IPage? Content { get; set; }
        public ISearchResultValue? SearchResult { get; set; }
    }
}
