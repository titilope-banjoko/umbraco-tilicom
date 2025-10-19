using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Providers.Contracts;

namespace Tilicom.Persistence.Providers
{
    public class NodeUrlProvider : INodeUrlProvider
    {
        private readonly IPublishedUrlProvider _publishedUrlProvider;

        public NodeUrlProvider(IPublishedUrlProvider publishedUrlProvider)
        {
            _publishedUrlProvider = publishedUrlProvider.ThrowIfNull();
        }

        public string GetPageUrl(Guid pageKey, string? culture = null)
        {
            var url = _publishedUrlProvider.GetUrl(pageKey, UrlMode.Relative, culture);
            return url;
        }

        public string GetPageAbsoluteUrl(Guid pageKey, string? culture = null)
        {
            var url = _publishedUrlProvider.GetUrl(pageKey, UrlMode.Absolute, culture);
            return url;
        }

        public string GetMediaUrl(Guid mediaKey, string? culture = null)
        {
            var mediaUrl = _publishedUrlProvider.GetMediaUrl(mediaKey, UrlMode.Relative, culture);
            return mediaUrl;
        }

        public string GetMediaAbsoluteUrl(Guid mediaKey, string? culture = null)
        {
            var mediaUrl = _publishedUrlProvider.GetMediaUrl(mediaKey, UrlMode.Absolute, culture);
            return mediaUrl;
        }
    }
}
