using Tilicom.Persistence.ViewModels.Media.Contracts;

namespace Tilicom.Persistence.ViewModels.Media
{
    public class FileViewModel : IMediaPickerValue
    {
        public FileViewModel()
        {
            Url = string.Empty;
        }

        public string Url { get; set; }
    }
}
