using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.ViewModels.Modules;

namespace Tilicom.Persistence.Factories.ModuleViewModelFactories
{
    public class ScriptModuleViewModelFactory : IViewModelFactory<ScriptModuleViewModel, Models.Script>
    {
        public ScriptModuleViewModel CreateViewModel(Models.Script page)
        {
            var viewModel = new ScriptModuleViewModel();
            viewModel.Position = page.Position ?? string.Empty;
            viewModel.Script = page.Source ?? string.Empty;

            return viewModel;
        }
    }
}
