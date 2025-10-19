using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Pages;

namespace Tilicom.Persistence.Factories.PageViewModelFactories
{
    public class Error404ViewModelFactory : IViewModelFactory<Error404PageViewModel, Error404Page>
    {
        public Error404PageViewModel CreateViewModel(Error404Page page)
        {
            var viewModel = new Error404PageViewModel();

            viewModel.PageTitle = page.PageTitle ?? string.Empty;

            return viewModel;
        }
    }
}
