using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Services.Contracts;
using Tilicom.Persistence.ViewModels.Pages;
using Tilicom.Persistence.ViewModels.Pages.Contracts;
using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.Services
{
    public class ViewModelService : IViewModelService
    {
        private readonly INodeService _nodeService;
        private readonly ISiteService _siteService;
        private readonly IViewModelIndustry _viewModelIndustry;

        public ViewModelService(
            INodeService nodeService,
            ISiteService siteService,
            IViewModelIndustry viewModelIndustry)
        {
            _nodeService = nodeService.ThrowIfNull();
            _siteService = siteService.ThrowIfNull();
            _viewModelIndustry = viewModelIndustry.ThrowIfNull();
        }

        public TPageViewModel? GetPageViewModel<TPageViewModel, TPage>(Guid pageKey) where TPageViewModel : IPageViewModel where TPage : IPage
        {
            var page = _nodeService.GetPage<IPage>(pageKey);
            if (page == null)
            {
                return default;
            }

            var viewModelFactory = _viewModelIndustry.CreateFactory<TPageViewModel, TPage>();
            var viewModel = viewModelFactory.CreateViewModel((TPage)page);

            var rootNode = _nodeService.GetSiteByNodeKey(page.Key) as HomePage;
            if (rootNode != null)
            {
                viewModel.Header = _viewModelIndustry.CreateFactory<HeaderViewModel, IHeader>().CreateViewModel(rootNode);
                viewModel.Footer = _viewModelIndustry.CreateFactory<FooterViewModel, IFooter>().CreateViewModel(rootNode);
                if (page is IPageSeo pageSeo)
                {
                    viewModel.Seo = _viewModelIndustry.CreateFactory<SeoViewModel, IPageSeo>().CreateViewModel(pageSeo);
                }
                if (page is IPageOpenGraph pageOpenGraph)
                {
                    viewModel.OpenGraph = _viewModelIndustry.CreateFactory<OpenGraphViewModel, IPageOpenGraph>().CreateViewModel(pageOpenGraph);
                }
            }

            return viewModel;
        }

        public XmlSitemapViewModel GetXmlSitemapViewModel(Guid rootPageKey)
        {
            var homePage = _nodeService.GetPage<HomePage>(rootPageKey);
            var sitemapPages = _siteService.GetXmlSitemapPages(homePage);

            var viewModelFactory = _viewModelIndustry.CreateFactory<XmlSitemapItemViewModel, IPageSeo>();

            var viewModel = new XmlSitemapViewModel();
            viewModel.Items.AddRange(sitemapPages.Where(s => s != null).Select(s => viewModelFactory.CreateViewModel(s)));

            return viewModel;
        }
    }
}
