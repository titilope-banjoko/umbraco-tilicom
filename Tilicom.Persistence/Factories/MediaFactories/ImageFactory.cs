using System.Globalization;
using System.Text.RegularExpressions;
using Umbraco.Cms.Core.Media;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
using Umbraco.Cms.Core.Routing;
using Umbraco.Extensions;
using Tilicom.Persistence.Configuration.Contracts;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Factories.Contracts;
using Tilicom.Persistence.ViewModels.Media;
using static Umbraco.Cms.Core.PropertyEditors.ValueConverters.ImageCropperValue;
using ImageCropperOptions = Tilicom.Persistence.Models.ImageCropperOptions;

namespace Tilicom.Persistence.Factories
{
    public sealed partial class ImageFactory : IImageFactory
    {
        [GeneratedRegex(@"\.svg")]
        private static partial Regex IsSvgRegex();

        [GeneratedRegex(@"\.gif")]
        private static partial Regex IsGifRegex();

        [GeneratedRegex(@"\?\S")]
        private static partial Regex HasQueryRegex();

        private readonly IPublishedUrlProvider _publishedUrlProvider;
        private readonly IImageUrlGenerator _imageUrlGenerator;
        private readonly IPublishedValueFallback _publishedValueFallback;
        private readonly IImageSettingsConfiguration _imageSettingsConfiguration;

        public ImageFactory(
            IPublishedUrlProvider publishedUrlProvider,
            IImageUrlGenerator imageUrlGenerator,
            IPublishedValueFallback publishedValueFallback,
            IImageSettingsConfiguration imageSettingsConfiguration)
        {
            _publishedUrlProvider = publishedUrlProvider.ThrowIfNull();
            _imageUrlGenerator = imageUrlGenerator.ThrowIfNull();
            _publishedValueFallback = publishedValueFallback.ThrowIfNull();
            _imageSettingsConfiguration = imageSettingsConfiguration.ThrowIfNull();
        }

        public ImageViewModel? Create(MediaWithCrops media)
        {
            return Create(media, UrlMode.Default);
        }

        public ImageViewModel? Create(MediaWithCrops media, UrlMode mode, ImageCropperOptions? cropperOptions = null)
        {
            var mediaUrlString = cropperOptions == null
                                    ? GetImageUrl(media,
                                                _publishedUrlProvider,
                                                _imageSettingsConfiguration,
                                                mode)
                                    : GetCropUrl(media,
                                                _publishedUrlProvider,
                                                _imageUrlGenerator,
                                                _imageSettingsConfiguration,
                                                _publishedValueFallback,
                                                mode,
                                                cropperOptions);

            if (!string.IsNullOrEmpty(mediaUrlString))
            {
                var imageViewModel = new ImageViewModel();
                imageViewModel.AlternateText = GetAlternateText(media) ?? string.Empty;
                imageViewModel.Url = mediaUrlString;
                if (media is IPublishedContent content)
                {
                    imageViewModel.Height = content.GetProperty("umbracoHeight")?.Value<string>(_publishedValueFallback) ?? string.Empty;
                    imageViewModel.Width = content.GetProperty("umbracoWidth")?.Value<string>(_publishedValueFallback) ?? string.Empty;
                    imageViewModel.Type = content.GetProperty("umbracoExtension")?.Value<string>(_publishedValueFallback) ?? string.Empty;
                }
                return imageViewModel;
            }

            return null;
        }

        private string? GetAlternateText(MediaWithCrops? media)
        {
            const string propertyAlias = "alternateText";

            if (media == null)
            {
                return string.Empty;
            }

            if (!media.HasProperty(propertyAlias))
            {
                throw new InvalidOperationException($"There is no media property with alias '{propertyAlias}'.");
            }

            return media.Content.Value<string>(_publishedValueFallback, propertyAlias);
        }

        private static string? GetImageUrl(
            MediaWithCrops? media,
            IPublishedUrlProvider publishedUrlProvider,
            IImageSettingsConfiguration imageSettings,
            UrlMode mode)
        {
            if (media == null)
            {
                return string.Empty;
            }

            string imageUrl = media.MediaUrl(publishedUrlProvider, mode: mode);

            return AppendFormatQueryParameter(imageSettings, imageUrl);
        }

        private static string? GetCropUrl(
            MediaWithCrops? media,
            IPublishedUrlProvider publishedUrlProvider,
            IImageUrlGenerator imageUrlGenerator,
            IImageSettingsConfiguration imageSettings,
            IPublishedValueFallback publishedValueFallback,
            UrlMode mode,
            ImageCropperOptions cropperOptions)
        {
            if (media == null)
            {
                return null;
            }

            var mediaUrl = media.MediaUrl(publishedUrlProvider, mode: mode);

            if (cropperOptions == null) return GetCropNotFoundUrl(mediaUrl);

            var (crop, options) = GetCropAndCropperOptions(
                                    media,
                                    mediaUrl,
                                    publishedValueFallback,
                                    cropperOptions);

            if (crop == null || options == null)
                return GetCropNotFoundUrl(mediaUrl);

            var cacheBusterValue = media
                                    .Content
                                    .UpdateDate
                                    .ToFileTimeUtc()
                                    .ToString(CultureInfo.InvariantCulture);

            options.Width = cropperOptions.IgnoreWidth ? null : crop.Width;
            options.Height = cropperOptions.IgnoreHeight ? null : crop.Height;
            options.ImageCropMode = cropperOptions.PreferredCropMode;
            options.CacheBusterValue = cacheBusterValue;
            options.ImageCropAnchor = GetPreferredAnchor(cropperOptions, crop, media);

            var imageurl = imageUrlGenerator.GetImageUrl(options);
            return AppendFormatQueryParameter(imageSettings, imageurl);
        }

        private static (ImageCropperCrop?, ImageUrlGenerationOptions?) GetCropAndCropperOptions(
            MediaWithCrops media,
            string mediaUrl,
            IPublishedValueFallback publishedValueFallback,
            ImageCropperOptions cropperOptions)
        {
            var mediaCrops = media.Content.Value(publishedValueFallback, "umbracoFile") as ImageCropperValue;
            var crop = media.LocalCrops?.GetCrop(cropperOptions.CropAlias);
            var useLocal = crop is not null;
            crop = useLocal ? crop : mediaCrops?.GetCrop(cropperOptions.CropAlias);

            var chosenCropType = useLocal ? media.LocalCrops : mediaCrops;
            if (crop is null) return (null, null);

            var options = chosenCropType?
                .GetCropBaseOptions(mediaUrl, crop, preferFocalPoint: false);

            return (crop, options);
        }

        private static string GetCropNotFoundUrl(string mediaUrl)
            => $"{mediaUrl}?crop=notfound";

        private static ImageCropAnchor? GetPreferredAnchor(ImageCropperOptions options, ImageCropperCrop crop, MediaWithCrops media)
        {
            var isPreferredAnchor = options.PreferredAnchor != null && crop.Coordinates == null && !media.LocalCrops.HasFocalPoint();
            return isPreferredAnchor ? options.PreferredAnchor : null;
        }

        private static string? AppendFormatQueryParameter(IImageSettingsConfiguration imageSettings, string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageSettings.Format)) return imageUrl;

            if (string.IsNullOrWhiteSpace(imageUrl)) return imageUrl;

            if (IsSvgRegex().IsMatch(imageUrl)) return imageUrl;

            if (IsGifRegex().IsMatch(imageUrl)) return imageUrl;

            bool hasQueryString = HasQueryRegex().IsMatch(imageUrl);
            string completeImageUrl = hasQueryString
                    ? $"{imageUrl}&format={imageSettings.Format}"
                    : $"{imageUrl}?format={imageSettings.Format}";

            return AppendFormatQualityQueryParameter(imageSettings, completeImageUrl);
        }

        private static string AppendFormatQualityQueryParameter(IImageSettingsConfiguration imageSettings, string formatUrl)
        {
            string[] FormatsWithQualitySetting = new string[] { "jpeg", "webp" };

            if (!FormatsWithQualitySetting.Contains(imageSettings.Format))
                return formatUrl;

            return $"{formatUrl}&quality={imageSettings.Quality}";
        }
    }
}
