using Tilicom.Persistence.ViewModels.Contracts;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.ViewModels.Shared
{
    public class HeaderViewModel : IBaseViewModel
    {
        public HeaderViewModel()
        {
            LogoUrl = string.Empty;
            MainNavigation = [];
        }

        public string LogoUrl { get; set; }
        public ImageViewModel? Logo { get; set; }
        public ImageViewModel? LogoMobile { get; set; }
        public List<NavigationItemViewModel> MainNavigation { get; set; }
    }
}
