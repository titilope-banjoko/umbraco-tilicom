using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.Converters
{
    internal sealed class ImageMediaPickerValueConverter
    {
        private readonly IImageFactory _imageFactory;

        public ImageMediaPickerValueConverter(IImageFactory imageFactory)
        {
            _imageFactory = imageFactory.ThrowIfNull();
        }

        public List<ImageViewModel?> CreateMultiple(IEnumerable<MediaWithCrops> mediaItems)
        {
            return mediaItems.Select(Create).ToList();
        }

        public ImageViewModel? Create(MediaWithCrops mediaItem)
        {
            var cropAlias = mediaItem.LocalCrops.Crops?.FirstOrDefault()?.Alias;
            var crops = cropAlias != null ? new ImageCropperOptions { CropAlias = cropAlias } : null;
            return _imageFactory.Create(mediaItem, UrlMode.Default, crops);
        }
    }
}
