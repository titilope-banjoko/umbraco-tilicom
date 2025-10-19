using Tilicom.Persistence.ViewModels.Contracts;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.ViewModels.Shared
{
    public class OpenGraphViewModel : IBaseViewModel
    {
        public OpenGraphViewModel()
        {
            Title = string.Empty;
            Description = string.Empty;
            CanonicalUrl = string.Empty;
            Locale = string.Empty;
            SiteName = string.Empty;
            Type = string.Empty;
        }

        public string Title { get; set; }
        public string Description { get; set; }
        public ImageViewModel? Image { get; set; }
        public string CanonicalUrl { get; set; }
        public string Locale { get; set; }
        public string SiteName { get; set; }

        public string Type { get; set; }
    }
}
