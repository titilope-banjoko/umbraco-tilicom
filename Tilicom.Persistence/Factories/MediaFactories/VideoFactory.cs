using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.Factories.MediaFactories
{
    public sealed class VideoFactory : IVideoFactory
    {
        private readonly IPublishedUrlProvider _publishedUrlProvider;

        public VideoFactory(IPublishedUrlProvider publishedUrlProvider)
        {
            _publishedUrlProvider = publishedUrlProvider.ThrowIfNull();
        }

        public VideoViewModel Create(UmbracoMediaVideo video, UrlMode urlMode)
        {
            var url = _publishedUrlProvider.GetMediaUrl(video, urlMode);
            var viewModel = new VideoViewModel();
            viewModel.Url = url;

            return viewModel;
        }
    }
}
