using Tilicom.Persistence.ViewModels.Media.Contracts;

namespace Tilicom.Persistence.ViewModels.Media
{
    public class VideoViewModel : IMediaPickerValue
    {
        public VideoViewModel()
        {
            Url = string.Empty;
        }

        public string Url { get; set; }
    }
}
