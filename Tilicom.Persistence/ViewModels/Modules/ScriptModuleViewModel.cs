using Tilicom.Persistence.ViewModels.Modules.Contracts;

namespace Tilicom.Persistence.ViewModels.Modules
{
    public class ScriptModuleViewModel : IBaseModuleViewModel
    {
        public ScriptModuleViewModel()
        {
            Position = string.Empty;
            Script = string.Empty;
        }

        public string Position { get; set; }

        public string Script { get; set; }
    }
}
