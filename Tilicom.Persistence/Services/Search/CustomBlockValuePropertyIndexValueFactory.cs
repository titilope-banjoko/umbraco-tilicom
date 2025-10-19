using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.PropertyEditors;

namespace Tilicom.Persistence.Services.Search
{
    public class CustomBlockValuePropertyIndexValueFactory : DefaultPropertyIndexValueFactory, IBlockValuePropertyIndexValueFactory
    {
    }

    public class CustomBlockValuePropertyIndexValueFactoryComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder)
        {
            builder.Services.AddSingleton<IBlockValuePropertyIndexValueFactory, CustomBlockValuePropertyIndexValueFactory>();
            builder.Components().Append<SiteSearchIndexComponent>();
        }
    }
}
