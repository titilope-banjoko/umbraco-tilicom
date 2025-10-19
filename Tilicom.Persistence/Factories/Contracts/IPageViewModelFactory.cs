using Umbraco.Cms.Core.Models.PublishedContent;
using Tilicom.Persistence.ViewModels.Contracts;

namespace Tilicom.Persistence.Factories.Contracts
{
    public interface IViewModelFactory<out TViewModel, in TPage> where TPage : IPublishedElement
                                                              where TViewModel : IBaseViewModel
    {
        TViewModel CreateViewModel(TPage page);
    }
}
