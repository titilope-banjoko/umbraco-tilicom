using Umbraco.Cms.Core.Models.PublishedContent;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.Factories.Contracts
{
    public interface IFileFactory
    {
        FileViewModel Create(Models.File file, UrlMode urlMode);
    }
}
