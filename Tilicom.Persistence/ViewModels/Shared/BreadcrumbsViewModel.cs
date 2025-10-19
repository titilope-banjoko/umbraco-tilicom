using Tilicom.Persistence.ViewModels.Contracts;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.ViewModels.Shared
{
    public class BreadcrumbsViewModel : IBaseViewModel
    {
        public BreadcrumbsViewModel()
        {
            Links = new List<LinkViewModel>();
        }

        public List<LinkViewModel> Links { get; set; }
    }
}
