using Tilicom.Persistence.ViewModels.Contracts;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.ViewModels.Shared
{
    public class SeoViewModel : IBaseViewModel
    {
        public SeoViewModel()
        {
            SeoTitle = string.Empty;
            SeoDescription = string.Empty;
            SeoKeywords = string.Empty;
            CanonicalLink = string.Empty;
            AlternateLanguageLinks = new List<AlternateLinkViewModel>();
        }

        public string SeoTitle { get; set; }
        public string SeoDescription { get; set; }
        public string SeoKeywords { get; set; }
        public string CanonicalLink { get; set; }
        public List<AlternateLinkViewModel> AlternateLanguageLinks { get; set; }
        public bool HideFromSearchEngines { get; set; }
    }
}
