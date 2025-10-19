using Umbraco.Cms.Core.DeliveryApi;
using Umbraco.Cms.Core.Logging;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Serialization;
using Umbraco.Cms.Core.Web;
using Tilicom.Persistence.ViewModels.Media;

using CmsModels = Umbraco.Cms.Core.Models;

namespace Tilicom.Persistence.Converters
{
    public sealed class LinkValueConverter : MultiUrlPickerValueConverter
    {
        public LinkValueConverter(
            IPublishedSnapshotAccessor publishedSnapshotAccessor,
            IProfilingLogger proflog,
            IJsonSerializer jsonSerializer,
            IUmbracoContextAccessor umbracoContextAccessor,
            IPublishedUrlProvider publishedUrlProvider,
            IApiContentNameProvider apiContentNameProvider,
            IApiMediaUrlProvider apiMediaUrlProvider,
            IApiContentRouteBuilder apiContentRouteBuilder)
            : base(publishedSnapshotAccessor, proflog, jsonSerializer, umbracoContextAccessor, publishedUrlProvider, apiContentNameProvider, apiMediaUrlProvider, apiContentRouteBuilder)
        {
        }

        public override Type GetPropertyValueType(IPublishedPropertyType propertyType) =>
            IsMultiple(propertyType) ?
                typeof(IEnumerable<LinkViewModel>) :
                typeof(LinkViewModel);

        public override object? ConvertIntermediateToObject(
            IPublishedElement owner,
            IPublishedPropertyType propertyType,
            PropertyCacheLevel referenceCacheLevel,
            object? inter,
            bool preview)
        {
            var value = base.ConvertIntermediateToObject(owner, propertyType, referenceCacheLevel, inter, preview);
            if (IsMultiple(propertyType) && value is IEnumerable<CmsModels.Link> links)
            {
                return CreateMultiple(links);
            }

            return value is not null ? Create((CmsModels.Link)value) : default;
        }

        private static List<LinkViewModel> CreateMultiple(IEnumerable<CmsModels.Link> links)
        {
            return links.Select(Create).ToList();
        }

        private static LinkViewModel Create(CmsModels.Link link)
        {
            return new LinkViewModel()
            {
                Text = link.Name ?? string.Empty,
                Target = link.Target ?? string.Empty,
                Url = link.Url ?? string.Empty
            };
        }

        private static bool IsMultiple(IPublishedPropertyType propertyType)
        {
            var configuration = propertyType.DataType.ConfigurationAs<MultiUrlPickerConfiguration>();

            if (configuration == null)
            {
                return false;
            }

            return configuration.MaxNumber != 1;
        }
    }
}
