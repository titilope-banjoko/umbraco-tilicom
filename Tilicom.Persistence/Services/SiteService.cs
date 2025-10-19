using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Services.Contracts;

namespace Tilicom.Persistence.Services
{
    public sealed class SiteService : ISiteService
    {
        private readonly INodeService _nodeService;

        public SiteService(INodeService nodeService)
        {
            _nodeService = nodeService.ThrowIfNull();
        }

        public IPage? GetDomainNode(Uri requestUri)
        {
            return _nodeService.GetRootNodeByUrl(requestUri);
        }

        public Error404Page? GetError404(Uri requestUri)
        {
            var domainNode = GetDomainNode(requestUri);

            if (domainNode == null)
            {
                return default;
            }

            var error404Page = _nodeService.GetChildNode<Error404Page>(domainNode.Key);

            return error404Page;
        }

        public string? GetRobotsTxtContent(Uri requestUri)
        {
            var domain = GetDomainNode(requestUri);
            if (domain != null)
            {
                var siteSettings = _nodeService.GetChildNode<IPage>(domain.Key) as ISiteSettings;
                return siteSettings?.Robots;
            }

            return null;
        }

        public List<IPageSeo> GetXmlSitemapPages(HomePage? homePage)
        {
            if (homePage == null)
            {
                return [];
            }

            var descendantPages = _nodeService.GetDescendantNodes<IPageSeo>(homePage.Key);
            var visiblePages = descendantPages.Where(p => !p.HideFromSearchEngines);

            return visiblePages.ToList();
        }
    }
}
