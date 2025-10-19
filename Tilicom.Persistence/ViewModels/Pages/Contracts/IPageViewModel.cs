using Tilicom.Persistence.ViewModels.Contracts;
using Tilicom.Persistence.ViewModels.Shared;

namespace Tilicom.Persistence.ViewModels.Pages.Contracts
{
    public interface IPageViewModel : IBaseViewModel
    {
        HeaderViewModel? Header { get; set; }
        FooterViewModel? Footer { get; set; }
        SeoViewModel? Seo { get; set; }
        OpenGraphViewModel? OpenGraph { get; set; }
        string PageTitle { get; set; }
        string BodyCssClass { get; }
    }
}
