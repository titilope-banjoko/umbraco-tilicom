namespace Tilicom.Persistence.Providers.Contracts
{
    public interface INodeUrlProvider
    {
        string GetPageUrl(Guid pageKey, string? culture = null);

        string GetPageAbsoluteUrl(Guid pageKey, string? culture = null);

        string GetMediaUrl(Guid mediaKey, string? culture = null);

        string GetMediaAbsoluteUrl(Guid mediaKey, string? culture = null);
    }
}
