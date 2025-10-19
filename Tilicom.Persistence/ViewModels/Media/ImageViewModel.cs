using Tilicom.Persistence.ViewModels.Media.Contracts;

namespace Tilicom.Persistence.ViewModels.Media
{
    public class ImageViewModel : IMediaPickerValue
    {
        public ImageViewModel()
        {
            Url = string.Empty;
            AlternateText = string.Empty;
            Type = string.Empty;
            Width = string.Empty;
            Height = string.Empty;
        }

        public string Url { get; set; }
        public string AlternateText { get; set; }
        public string Type { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
    }
}
