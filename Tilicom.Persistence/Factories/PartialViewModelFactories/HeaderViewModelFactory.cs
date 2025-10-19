using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Services.Contracts;
using Tilicom.Persistence.ViewModels.Media;
using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.Factories.PartialViewModelFactories
{
    public class HeaderViewModelFactory : IViewModelFactory<HeaderViewModel, IHeader>
    {
        private readonly IPublishedUrlProvider _publishedUrlProvider;
        private readonly INodeService _nodeService;

        public HeaderViewModelFactory(IPublishedUrlProvider publishedUrlProvider, INodeService nodeService)
        {
            _publishedUrlProvider = publishedUrlProvider;
            _nodeService = nodeService;
        }

        public HeaderViewModel CreateViewModel(IHeader header)
        {
            var viewModel = new HeaderViewModel();

            if (header.HeaderLogo is ImageViewModel image)
            {
                viewModel.Logo = image;
            }

            if (header.HeaderLogoMobile is ImageViewModel logoMobile)
            {
                viewModel.LogoMobile = logoMobile;
            }

            viewModel.LogoUrl = _publishedUrlProvider.GetUrl(((IPage)header).Id);

            if (header.MainNavigation != null)
            {
                viewModel.MainNavigation = new List<NavigationItemViewModel>();
                foreach (var link in header.MainNavigation)
                {
                    viewModel.MainNavigation.Add(Create(link));
                }
            }

            return viewModel;
        }

        private NavigationItemViewModel Create(IPublishedContent content)
        {
            var navigationItemViewModel = new NavigationItemViewModel();
            navigationItemViewModel.Title = content.Name ?? string.Empty;
            navigationItemViewModel.Url = _publishedUrlProvider.GetUrl(content.Id);

            var descendants = _nodeService.GetDescendantNodes<IPublishedContent>(content.Key);

            if (descendants.Count > 0)
            {
                navigationItemViewModel.SubItems = [];

                foreach (var link in descendants)
                {
                    navigationItemViewModel.SubItems.Add(Create(link));
                }
            }

            return navigationItemViewModel;
        }
    }
}
