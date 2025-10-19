using Umbraco.Cms.Infrastructure.Examine;

namespace Tilicom.Persistence.Services.Search.Indexes
{
    public interface IIndexConfig
    {
        IContentValueSetValidator GetContentValueSetValidator();
    }
}
