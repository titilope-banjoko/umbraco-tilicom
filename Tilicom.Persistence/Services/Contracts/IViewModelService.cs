using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Pages;
using Tilicom.Persistence.ViewModels.Pages.Contracts;

namespace Tilicom.Persistence.Services.Contracts
{
    public interface IViewModelService
    {
        TPageViewModel? GetPageViewModel<TPageViewModel, TPage>(Guid pageKey) where TPageViewModel : IPageViewModel where TPage : IPage;

        XmlSitemapViewModel GetXmlSitemapViewModel(Guid rootPageKey);
    }
}
