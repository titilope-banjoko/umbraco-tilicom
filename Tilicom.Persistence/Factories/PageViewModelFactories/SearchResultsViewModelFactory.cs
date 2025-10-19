using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Pages;

namespace Tilicom.Persistence.Factories.PageViewModelFactories
{
    public class SearchResultsViewModelFactory : IViewModelFactory<SearchResultsPageViewModel, SearchResultsPage>
    {
        public SearchResultsPageViewModel CreateViewModel(SearchResultsPage page)
        {
            var viewModel = new SearchResultsPageViewModel();
            viewModel.PageTitle = page.PageTitle ?? string.Empty;

            return viewModel;
        }
    }
}
