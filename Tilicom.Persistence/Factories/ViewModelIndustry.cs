using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.ViewModels.Contracts;

namespace Tilicom.Persistence.Factories
{
    public class ViewModelIndustry : IViewModelIndustry
    {
        private readonly IServiceProvider _provider;
        private readonly Dictionary<Tuple<Type, Type>, Type> _registeredFactories;

        public ViewModelIndustry(IServiceProvider provider)
        {
            _registeredFactories = [];
            _provider = provider;

            // register all factories
            var types = GetType().Assembly
                        .GetTypes()
                        .Where(t => !t.IsInterface)
                        .Where(t => t.GetInterfaces().Any(s => s.IsGenericType && s.GetGenericTypeDefinition() == typeof(IViewModelFactory<,>)));

            foreach (var type in types)
            {
                // register
                var genericArguments = type.GetInterfaces().ElementAt(0).GetGenericArguments();

                var viewModelType = genericArguments[0];
                var pageType = genericArguments[1];

                _registeredFactories.Add(new Tuple<Type, Type>(viewModelType, pageType), type);
            }
        }

        public List<object> GetFactories(Type type)
        {
            var factories = new List<object>();
            foreach (var key in _registeredFactories.Keys)
            {
                if (key.Item2 == type)
                {
                    var factory = _provider.CreateInstance(_registeredFactories[key]);

                    factories.Add(factory);
                }
            }

            return factories;
        }

        public IViewModelFactory<TPageViewModel, TPage> CreateFactory<TPageViewModel, TPage>()
            where TPageViewModel : IBaseViewModel
            where TPage : IPublishedElement
        {
            var pageFactoryType = new Tuple<Type, Type>(typeof(TPageViewModel), typeof(TPage));
            var contains = _registeredFactories.ContainsKey(pageFactoryType);

            if (contains)
            {
                return (IViewModelFactory<TPageViewModel, TPage>)_provider.CreateInstance(_registeredFactories[pageFactoryType]);
            }

            throw new NotImplementedException();
        }
    }
}
