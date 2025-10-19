using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Helpers.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.Factories.PartialViewModelFactories
{
    public class SiteSettingsViewModelFactory : IViewModelFactory<SiteSettingsViewModel, ISiteSettings>
    {
        private readonly IModuleHelper _moduleHelper;

        public SiteSettingsViewModelFactory(IModuleHelper moduleHelper)
        {
            _moduleHelper = moduleHelper;
        }

        public SiteSettingsViewModel CreateViewModel(ISiteSettings page)
        {
            var viewModel = new SiteSettingsViewModel();
            viewModel.SiteName = page.SiteName ?? string.Empty;
            viewModel.Robots = page.Robots ?? string.Empty;

            if (page.Scripts != null)
            {
                viewModel.Scripts = _moduleHelper.GetModules(page.Scripts);
            }

            return viewModel;
        }
    }
}
