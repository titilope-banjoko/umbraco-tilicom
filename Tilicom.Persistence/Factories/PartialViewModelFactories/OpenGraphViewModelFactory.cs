using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Providers.Contracts;
using Tilicom.Persistence.Services.Contracts;
using Tilicom.Persistence.ViewModels.Media;
using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.Factories.PartialViewModelFactories
{
    public class OpenGraphViewModelFactory : IViewModelFactory<OpenGraphViewModel, IPageOpenGraph>
    {
        private readonly INodeUrlProvider _nodeUrlProvider;
        private readonly INodeService _nodeService;
        private readonly ITranslationService _translationService;

        public OpenGraphViewModelFactory(INodeUrlProvider nodeUrlProvider, INodeService nodeService, ITranslationService translationService)
        {
            _nodeUrlProvider = nodeUrlProvider;
            _nodeService = nodeService;
            _translationService = translationService;
        }

        public OpenGraphViewModel CreateViewModel(IPageOpenGraph openGraph)
        {
            var viewModel = new OpenGraphViewModel();

            viewModel.Title = openGraph.OpenGraphTitle ?? string.Empty;
            viewModel.Description = openGraph.OpenGraphDescription ?? string.Empty;
            viewModel.Locale = _translationService.GetCurrentCulture() ?? string.Empty;

            var pageId = ((IPage)openGraph).Key;
            viewModel.CanonicalUrl = _nodeUrlProvider.GetPageAbsoluteUrl(pageId);

            var siteSettings = _nodeService.GetSiteByNodeKey(pageId) as SiteSettings;
            viewModel.SiteName = siteSettings?.SiteName ?? string.Empty;
            if (openGraph.OpenGraphImage is ImageViewModel imageViewModel)
            {
                viewModel.Image = imageViewModel;
            }

            return viewModel;
        }
    }
}
