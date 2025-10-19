using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Pages;
using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.Factories.PageViewModelFactories
{
    public class HomepageViewModelFactory : IViewModelFactory<HomePageViewModel, HomePage>
    {
        private readonly IViewModelIndustry _viewModelIndustry;

        public HomepageViewModelFactory(IViewModelIndustry pageViewModelIndustry)
        {
            _viewModelIndustry = pageViewModelIndustry;
        }

        HomePageViewModel IViewModelFactory<HomePageViewModel, HomePage>.CreateViewModel(HomePage page)
        {
            var viewModel = new HomePageViewModel();

            viewModel.PageTitle = page.PageTitle ?? string.Empty;
            viewModel.ModifiedTime = page.UpdateDate;
            viewModel.PublishedTime = page.IsPublished() ? page.UpdateDate : null;

            viewModel.Seo = _viewModelIndustry.CreateFactory<SeoViewModel, IPageSeo>().CreateViewModel(page);
            viewModel.OpenGraph = _viewModelIndustry.CreateFactory<OpenGraphViewModel, IPageOpenGraph>().CreateViewModel(page);
            viewModel.Breadcrumbs = _viewModelIndustry.CreateFactory<BreadcrumbsViewModel, IPage>().CreateViewModel(page);

            return viewModel;
        }
    }
}
