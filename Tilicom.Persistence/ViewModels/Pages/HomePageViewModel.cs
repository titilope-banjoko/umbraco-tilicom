using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.ViewModels.Pages
{
    public class HomePageViewModel : BasePageViewModel
    {
        public BreadcrumbsViewModel? Breadcrumbs { get; set; }

        public DateTime? PublishedTime { get; set; }

        public DateTime ModifiedTime { get; set; }
    }
}
