using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
using Umbraco.Extensions;
using Tilicom.Persistence.Configuration;
using Tilicom.Persistence.Configuration.Contracts;
using Tilicom.Persistence.Factories;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Factories.MediaFactories;
using Tilicom.Persistence.Helpers;
using Tilicom.Persistence.Helpers.Contracts;
using Tilicom.Persistence.Providers;
using Tilicom.Persistence.Providers.Contracts;
using Tilicom.Persistence.Services;
using Tilicom.Persistence.Services.Contracts;

namespace Tilicom.Persistence
{
    public static class DependencyInjection
    {
        public static IUmbracoBuilder AddPersistence(this IUmbracoBuilder builder)
        {
            _ = builder.Services.AddPersistence();

            _ = builder
                    .PropertyValueConverters()
                    .Remove<MediaPickerWithCropsValueConverter>()
                    .Remove<MultiUrlPickerValueConverter>();

            return builder;
        }

        public static IServiceCollection AddPersistence(this IServiceCollection services)
        {
            return services
                .AddConfiguration()
                .AddFactories(typeof(IPartialViewModalFactory))
                .AddTransient<INodeUrlProvider, NodeUrlProvider>()
                .AddTransient<INodeService, NodeService>()
                .AddTransient<ISiteService, SiteService>()
                .AddTransient<IFileFactory, FileFactory>()
                .AddTransient<IVideoFactory, VideoFactory>()
                .AddTransient<IImageFactory, ImageFactory>()
                .AddTransient<IModuleHelper, ModuleHelper>()
                .AddTransient<IViewModelService, ViewModelService>()
                .AddSingleton<ITranslationService, TranslationService>()
                .AddSingleton<IViewModelIndustry, ViewModelIndustry>();
        }

        private static IServiceCollection AddFactories(this IServiceCollection services, Type factoryInterface)
        {
            factoryInterface.Assembly
                        .GetTypes()
                        .Where(t => !t.IsInterface)
                        .Where(t => t.IsAssignableTo(factoryInterface))
                        .ToList()
                        .ForEach(s => services.AddSingleton(s));

            return services;
        }

        private static IServiceCollection AddConfiguration(this IServiceCollection services)
        {
            return services
                .AddSingleton<IImageSettingsConfiguration, ImageSettingsConfiguration>();
        }
    }
}
