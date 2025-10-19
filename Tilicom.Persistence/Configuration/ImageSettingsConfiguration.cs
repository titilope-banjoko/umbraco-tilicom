using Microsoft.Extensions.Configuration;
using Tilicom.Persistence.Configuration.Contracts;
using Tilicom.Persistence.Extensions;

namespace Tilicom.Persistence.Configuration
{
    public sealed class ImageSettingsConfiguration : IImageSettingsConfiguration
    {
        public ImageSettingsConfiguration(IConfiguration configuration)
        {
            Format = configuration.ThrowIfNull().GetValue<string?>("ImageSettings:Format");
            Quality = configuration.ThrowIfNull().GetValue<int>("ImageSettings:Quality", 100);
        }

        public string? Format { get; }

        public int Quality { get; }
    }
}
