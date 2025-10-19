using Umbraco.Cms.Core.Models;

namespace Tilicom.Persistence.Models
{
    public class ImageCropperOptions
    {
        public ImageCropperOptions()
        {
            CropAlias = string.Empty;
        }

        public string CropAlias { get; set; }
        public bool IgnoreWidth { get; set; }
        public bool IgnoreHeight { get; set; }
        public ImageCropAnchor? PreferredAnchor { get; set; }
        public ImageCropMode? PreferredCropMode { get; set; }
    }
}
