using Umbraco.Cms.Core.Models.PublishedContent;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Media;

namespace Tilicom.Persistence.Factories.Contracts
{
    public interface IVideoFactory
    {
        VideoViewModel Create(UmbracoMediaVideo video, UrlMode urlMode);
    }
}
