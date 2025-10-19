namespace Tilicom.Persistence.Configuration.Contracts
{
    public interface IImageSettingsConfiguration
    {
        string? Format { get; }
        int Quality { get; }
    }
}
