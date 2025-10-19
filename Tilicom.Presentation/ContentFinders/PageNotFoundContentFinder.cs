using Umbraco.Cms.Core.Routing;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Contracts;

namespace Tilicom.Presentation.ContentFinders
{
    public class PageNotFoundContentFinder : IContentLastChanceFinder
    {
        private readonly ISiteService _siteService;

        public PageNotFoundContentFinder(ISiteService siteService)
        {
            _siteService = siteService.ThrowIfNull();
        }

        public Task<bool> TryFindContent(IPublishedRequestBuilder request)
        {
            var error404 = _siteService.GetError404(request.Uri);
            request.SetPublishedContent(error404);
            return Task.FromResult(true);
        }
    }
}
