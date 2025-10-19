using Tilicom.Persistence.Models;

namespace Tilicom.Persistence.Services.Contracts
{
    public interface ISiteService
    {
        Error404Page? GetError404(Uri requestUri);

        IPage? GetDomainNode(Uri requestUri);

        string? GetRobotsTxtContent(Uri requestUri);

        List<IPageSeo> GetXmlSitemapPages(HomePage? homePage);
    }
}
