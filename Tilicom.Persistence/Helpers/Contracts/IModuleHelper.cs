using Umbraco.Cms.Core.Models.Blocks;
using Tilicom.Persistence.ViewModels.Modules.Contracts;

namespace Tilicom.Persistence.Helpers.Contracts
{
    public interface IModuleHelper
    {
        List<IBaseModuleViewModel> GetModules(BlockListModel blocks);
    }
}
