using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.Factories.Contracts
{
    public interface IImageFactory
    {
        ImageViewModel? Create(MediaWithCrops media);

        ImageViewModel? Create(MediaWithCrops media, UrlMode mode, ImageCropperOptions? cropperOptions = null);
    }
}
