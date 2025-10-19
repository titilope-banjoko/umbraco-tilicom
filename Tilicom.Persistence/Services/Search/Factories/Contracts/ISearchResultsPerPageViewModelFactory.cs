using Tilicom.Persistence.Services.Search.Models;

namespace Tilicom.Persistence.Services.Search.Factories.Contracts
{
    public interface ISearchResultsPerPageViewModelFactory
    {
        SearchResultsPerPageViewModel CreateViewModel(
                                        IReadOnlyList<SearchResultItem> items,
                                        long totalResults,
                                        SearchTerm searchTerm);
    }
}
