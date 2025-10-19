using Umbraco.Cms.Core.Models.PublishedContent;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.Converters
{
    internal sealed class FileMediaPickerValueConverter
    {
        private readonly IFileFactory _fileFactory;

        public FileMediaPickerValueConverter(IFileFactory fileFactory)
        {
            _fileFactory = fileFactory.ThrowIfNull();
        }

        public List<FileViewModel> CreateMultiple(IEnumerable<Models.File> files)
        {
            return files.Select(Create).ToList();
        }

        public FileViewModel Create(Models.File file)
        {
            return _fileFactory.Create(file, UrlMode.Default);
        }
    }
}
