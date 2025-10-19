using Microsoft.Extensions.Configuration;

using Tilicom.Presentation.SecurityHeaders.Contracts;

namespace Tilicom.Presentation.SecurityHeaders.Configurations
{
    public sealed class SecurityHeadersConfiguration : ISecurityHeadersConfiguration
    {
        public SecurityHeadersConfiguration(IConfiguration configuration)
        {
            CspNonceAmountLazy = new Lazy<int>(() => configuration.GetValue<int>($"SecurityHeaders:CspNonceAmount"));
        }

        public int CspNonceAmount => CspNonceAmountLazy.Value;

        private Lazy<int> CspNonceAmountLazy { get; }
    }
}
