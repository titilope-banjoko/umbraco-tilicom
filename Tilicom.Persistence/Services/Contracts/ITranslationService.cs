using System.Globalization;

namespace Tilicom.Persistence.Services.Contracts
{
    public interface ITranslationService
    {
        string? GetValue(string key);

        string? GetValue(string key, string culture);

        string? GetValue(string key, CultureInfo culture);

        string? GetCurrentCulture();
    }
}
