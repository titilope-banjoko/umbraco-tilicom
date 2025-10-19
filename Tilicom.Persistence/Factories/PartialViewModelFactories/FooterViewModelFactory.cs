using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.Factories.PartialViewModelFactories
{
    public class FooterViewModelFactory : IViewModelFactory<FooterViewModel, IFooter>
    {
        public FooterViewModel CreateViewModel(IFooter footer)
        {
            var viewModel = new FooterViewModel();

            viewModel.CopyrightText = footer.FooterCopyrightText ?? string.Empty;
            viewModel.CopyrightYear = DateTime.Now.Year;

            return viewModel;
        }
    }
}
