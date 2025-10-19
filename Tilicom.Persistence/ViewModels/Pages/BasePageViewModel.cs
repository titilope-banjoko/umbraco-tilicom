using Tilicom.Persistence.ViewModels.Pages.Contracts;
using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.ViewModels.Pages
{
    public class BasePageViewModel : IPageViewModel
    {
        public BasePageViewModel()
        {
            PageTitle = string.Empty;
        }

        public HeaderViewModel? Header { get; set; }
        public FooterViewModel? Footer { get; set; }
        public SeoViewModel? Seo { get; set; }
        public OpenGraphViewModel? OpenGraph { get; set; }
        public string PageTitle { get; set; }
        public string BodyCssClass => string.Empty;
    }
}
