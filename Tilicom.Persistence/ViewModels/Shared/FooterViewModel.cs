using Tilicom.Persistence.ViewModels.Contracts;

namespace Tilicom.Persistence.ViewModels.Shared
{
    public class FooterViewModel : IBaseViewModel
    {
        public FooterViewModel()
        {
            CopyrightText = string.Empty;
        }

        public string CopyrightText { get; set; }
        public int CopyrightYear { get; set; }
    }
}
