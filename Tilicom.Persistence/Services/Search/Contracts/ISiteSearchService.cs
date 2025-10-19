using Tilicom.Persistence.Services.Search.Models;
using Tilicom.Persistence.Services.Search.Queries.Contracts;

namespace Tilicom.Persistence.Services.Search.Contracts
{
    public interface ISiteSearchService
    {
        ISiteSearchConfiguration Configuration { get; }

        SearchResultsPerPageViewModel? Search(
                                            ISearchQuery query,
                                            SearchTerm searchTerm,
                                            PaginationRequest paginationRequest);
    }
}
