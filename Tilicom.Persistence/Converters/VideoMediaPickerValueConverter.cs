using Umbraco.Cms.Core.Models.PublishedContent;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.Converters
{
    public class VideoMediaPickerValueConverter
    {
        private readonly IVideoFactory _videoFactory;

        public VideoMediaPickerValueConverter(IVideoFactory videoFactory)
        {
            _videoFactory = videoFactory;
        }

        public List<VideoViewModel> CreateMultiple(IEnumerable<UmbracoMediaVideo> videos)
        {
            return videos.Select(Create).ToList();
        }

        public VideoViewModel Create(UmbracoMediaVideo video)
        {
            return _videoFactory.Create(video, UrlMode.Default);
        }
    }
}
