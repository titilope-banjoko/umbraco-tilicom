using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Serialization;
using Umbraco.Cms.Infrastructure.DeliveryApi;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.Models;
using Tilicom.Persistence.ViewModels.Media.Contracts;

namespace Tilicom.Persistence.Converters
{
    public sealed class MediaPickerValueConverter : MediaPickerWithCropsValueConverter
    {
        private readonly Lazy<ImageMediaPickerValueConverter> ImageConverterLazy;
        private readonly Lazy<FileMediaPickerValueConverter> FileConverterLazy;
        private readonly Lazy<VideoMediaPickerValueConverter> VideoConverterLazy;

        public MediaPickerValueConverter(
            IPublishedSnapshotAccessor publishedSnapshotAccessor,
            IPublishedUrlProvider publishedUrlProvider,
            IPublishedValueFallback publishedValueFallback,
            IJsonSerializer jsonSerializer,
            IApiMediaWithCropsBuilder apiMediaWithCropsBuilder,
            IImageFactory imageFactory,
            IFileFactory fileFactory,
            IVideoFactory videoFactory)
            : base(publishedSnapshotAccessor, publishedUrlProvider, publishedValueFallback, jsonSerializer, apiMediaWithCropsBuilder)
        {
            ImageConverterLazy = new Lazy<ImageMediaPickerValueConverter>(() => new ImageMediaPickerValueConverter(imageFactory));
            FileConverterLazy = new Lazy<FileMediaPickerValueConverter>(() => new FileMediaPickerValueConverter(fileFactory));
            VideoConverterLazy = new Lazy<VideoMediaPickerValueConverter>(() => new VideoMediaPickerValueConverter(videoFactory));
        }

        public override Type GetPropertyValueType(IPublishedPropertyType propertyType)
            => IsMultipleDataType(propertyType.DataType)
                ? typeof(IEnumerable<IMediaPickerValue>)
                : typeof(IMediaPickerValue);

        public override object? ConvertIntermediateToObject(
            IPublishedElement owner,
            IPublishedPropertyType propertyType,
            PropertyCacheLevel referenceCacheLevel,
            object? inter,
            bool preview)
        {
            var value = base.ConvertIntermediateToObject(owner, propertyType, referenceCacheLevel, inter, preview);
            var isMultiple = IsMultipleDataType(propertyType.DataType);

            return isMultiple
                ? CreateMultiple(value as List<MediaWithCrops>)
                : Create(value as MediaWithCrops);
        }

        private static bool IsMultipleDataType(PublishedDataType dataType)
            => dataType
                .ConfigurationAs<MediaPicker3Configuration>()?
                .Multiple ?? false;

        private List<IMediaPickerValue?> CreateMultiple(List<MediaWithCrops>? mediaWithCropsList)
        {
            if (mediaWithCropsList is null) return new List<IMediaPickerValue?>();

            return mediaWithCropsList
                        .Select(Create)
                        .Where(media => media is not null)
                        .ToList();
        }

        private IMediaPickerValue? Create(MediaWithCrops? mediaWithCrops)
        {
            return mediaWithCrops?.Content switch
            {
                Image or UmbracoMediaVectorGraphics => ImageConverterLazy.Value.Create(mediaWithCrops),
                Models.File => FileConverterLazy.Value.Create((Models.File)mediaWithCrops.Content),
                UmbracoMediaVideo => VideoConverterLazy.Value.Create((UmbracoMediaVideo)mediaWithCrops.Content),
                _ => default
            };
        }
    }
}
