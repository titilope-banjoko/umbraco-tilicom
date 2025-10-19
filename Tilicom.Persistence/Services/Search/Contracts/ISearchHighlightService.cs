using Tilicom.Persistence.Services.Search.Models;
using Tilicom.Persistence.Services.Search.Models.Contracts;

namespace Tilicom.Persistence.Services.Search.Contracts
{
    public interface ISearchHighlightService
    {
        string GetHighlight(SearchTerm searchTerm, ISearchResultValue searchResult);
    }
}
