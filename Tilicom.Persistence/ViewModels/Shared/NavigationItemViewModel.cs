using Tilicom.Persistence.ViewModels.Contracts;

namespace Tilicom.Persistence.ViewModels.Shared
{
    public class NavigationItemViewModel : IBaseViewModel
    {
        public NavigationItemViewModel()
        {
            Title = string.Empty;
            Url = string.Empty;
            SubItems = new List<NavigationItemViewModel>();
        }

        public string Title { get; set; }
        public string Url { get; set; }
        public List<NavigationItemViewModel> SubItems { get; set; }
    }
}
