using Tilicom.Persistence.ViewModels.Contracts;
using Tilicom.Persistence.ViewModels.Modules.Contracts;

namespace Tilicom.Persistence.ViewModels.Shared
{
    public class SiteSettingsViewModel : IBaseViewModel
    {
        public SiteSettingsViewModel()
        {
            SiteName = string.Empty;
            Robots = string.Empty;
            Scripts = new List<IBaseModuleViewModel>();
        }

        public string SiteName { get; set; }

        public string Robots { get; set; }

        public List<IBaseModuleViewModel> Scripts { get; set; }
    }
}
