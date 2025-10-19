using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.Factories.MediaFactories
{
    public sealed class FileFactory : IFileFactory
    {
        private readonly IPublishedUrlProvider _publishedUrlProvider;

        public FileFactory(IPublishedUrlProvider publishedUrlProvider)
        {
            _publishedUrlProvider = publishedUrlProvider.ThrowIfNull();
        }

        public FileViewModel Create(Models.File file, UrlMode urlMode)
        {
            _ = file.ThrowIfNull();

            var url = _publishedUrlProvider.GetMediaUrl(file, urlMode);

            var viewModel = new FileViewModel();
            viewModel.Url = url ?? string.Empty;
            return viewModel;
        }
    }
}
