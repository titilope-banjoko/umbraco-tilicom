using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Services.Contracts;
using Tilicom.Persistence.ViewModels.Pages;
using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.Factories.PageViewModelFactories
{
    public class StandardContentPageViewModelFactory : IViewModelFactory<StandardContentPageViewModel, StandardContentPage>
    {
        private readonly IViewModelIndustry _viewModelIndustry;

        public StandardContentPageViewModelFactory(IViewModelIndustry pageViewModelIndustry, INodeService nodeService)
        {
            _viewModelIndustry = pageViewModelIndustry;
        }

        public StandardContentPageViewModel CreateViewModel(StandardContentPage page)
        {
            var viewModel = new StandardContentPageViewModel();

            viewModel.PageTitle = page.PageTitle ?? string.Empty;
            viewModel.Seo = _viewModelIndustry.CreateFactory<SeoViewModel, IPageSeo>().CreateViewModel(page);
            viewModel.OpenGraph = _viewModelIndustry.CreateFactory<OpenGraphViewModel, IPageOpenGraph>().CreateViewModel(page);
            viewModel.Breadcrumbs = _viewModelIndustry.CreateFactory<BreadcrumbsViewModel, IPage>().CreateViewModel(page);

            return viewModel;
        }
    }
}
