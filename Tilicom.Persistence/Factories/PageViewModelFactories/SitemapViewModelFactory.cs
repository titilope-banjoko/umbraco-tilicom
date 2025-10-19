using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.Providers.Contracts;
using Tilicom.Persistence.ViewModels.Pages;

namespace Tilicom.Persistence.Factories.PageViewModelFactories
{
    public class SitemapViewModelFactory : IViewModelFactory<XmlSitemapItemViewModel, IPageSeo>
    {
        private readonly INodeUrlProvider _nodeUrlProvider;

        public SitemapViewModelFactory(INodeUrlProvider nodeUrlProvider)
        {
            _nodeUrlProvider = nodeUrlProvider.ThrowIfNull();
        }

        public XmlSitemapItemViewModel CreateViewModel(IPageSeo page)
        {
            var sitemapItem = new XmlSitemapItemViewModel();

            sitemapItem.Url = _nodeUrlProvider.GetPageAbsoluteUrl(page.Key);
            sitemapItem.ChangeDate = page.UpdateDate;
            sitemapItem.ChangeFrequency = page.SitemapChangeFrequency ?? string.Empty;
            sitemapItem.Priority = page.SitemapPriority ?? string.Empty;

            return sitemapItem;
        }
    }
}
