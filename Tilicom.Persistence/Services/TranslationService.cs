using System.Globalization;
using Umbraco.Cms.Core.Dictionary;
using Umbraco.Cms.Core.Models.PublishedContent;
using Tilicom.Persistence.Extensions;
using Tilicom.Persistence.Services.Contracts;

namespace Tilicom.Persistence.Services
{
    public sealed class TranslationService : ITranslationService
    {
        private readonly CultureInfo _defaultCulture;
        private readonly ICultureDictionaryFactory _cultureDictionaryFactory;
        private readonly IVariationContextAccessor _variationContextAccessor;

        public TranslationService(ICultureDictionaryFactory cultureDictionaryFactory, IVariationContextAccessor variationContextAccessor)
        {
            _defaultCulture = Thread.CurrentThread.CurrentCulture;
            _cultureDictionaryFactory = cultureDictionaryFactory.ThrowIfNull();
            _variationContextAccessor = variationContextAccessor.ThrowIfNull();
        }

        public string? GetValue(string key)
        {
            return GetValue(key, _defaultCulture);
        }

        public string? GetValue(string key, string culture)
        {
            return GetValue(key, CultureInfo.GetCultureInfo(culture.ThrowIfNullOrWhiteSpace()));
        }

        public string? GetValue(string key, CultureInfo culture)
        {
            _ = key.ThrowIfNullOrWhiteSpace();

            Thread.CurrentThread.CurrentCulture = culture.ThrowIfNull();
            Thread.CurrentThread.CurrentUICulture = culture;

            var _cultureDictionary = _cultureDictionaryFactory.CreateDictionary();

            return _cultureDictionary[key];
        }

        public string? GetCurrentCulture()
        {
            return _variationContextAccessor.VariationContext?.Culture;
        }
    }
}
