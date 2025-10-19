using Umbraco.Cms.Core.Models.PublishedContent;
using Tilicom.Persistence.ViewModels.Contracts;

namespace Tilicom.Persistence.Factories.Contracts
{
    public interface IViewModelIndustry
    {
        IViewModelFactory<TPageViewModel, TPage> CreateFactory<TPageViewModel, TPage>() where TPageViewModel : IBaseViewModel where TPage : IPublishedElement;

        List<object> GetFactories(Type type);
    }
}
