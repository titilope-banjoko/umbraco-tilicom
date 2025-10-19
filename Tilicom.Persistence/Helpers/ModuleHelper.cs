using Umbraco.Cms.Core.Models.Blocks;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Helpers.Contracts;
using Tilicom.Persistence.ViewModels.Modules.Contracts;

namespace Tilicom.Persistence.Helpers
{
    public class ModuleHelper : IModuleHelper
    {
        private readonly IViewModelIndustry _viewModelIndustry;

        public ModuleHelper(IViewModelIndustry viewModelIndustry)
        {
            _viewModelIndustry = viewModelIndustry;
        }

        public List<IBaseModuleViewModel> GetModules(BlockListModel blocks)
        {
            var modules = new List<IBaseModuleViewModel>();

            var blockContent = blocks.Select(s => s.Content).Where(s => s is not null);

            foreach (var content in blockContent)
            {
                var factories = _viewModelIndustry.GetFactories(content.GetType());

                if (factories.Count != 0)
                {
                    var factory = factories[0];
                    var typeName = factory.ToString();
                    if (typeName != null)
                    {
                        var methodInfo = Type.GetType(typeName)?.GetMethod("CreateViewModel");

                        if (methodInfo?.Invoke(factory, [content]) is IBaseModuleViewModel viewModel)
                        {
                            modules.Add(viewModel);
                        }
                    }
                }
            }

            return modules;
        }
    }
}
