using System.Security.Cryptography;

using Tilicom.Persistence.Extensions;
using Tilicom.Presentation.SecurityHeaders.Contracts;

namespace Tilicom.Presentation.SecurityHeaders
{
    public sealed class ContentSecurityPolicyNonceService : IContentSecurityPolicyNonceService
    {
        private readonly ISecurityHeadersConfiguration _configuration;
        private string? _nonce;

        public ContentSecurityPolicyNonceService(ISecurityHeadersConfiguration configuration)
        {
            _configuration = configuration.ThrowIfNull();
        }

        public string GetNonce()
        {
            return _nonce ??= GenerateNonce();
        }

        private string GenerateNonce()
        {
            var nonceBytes = new byte[_configuration.CspNonceAmount];
            using var randomNumberGenerator = RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(nonceBytes);

            return Convert.ToBase64String(nonceBytes);
        }
    }
}
