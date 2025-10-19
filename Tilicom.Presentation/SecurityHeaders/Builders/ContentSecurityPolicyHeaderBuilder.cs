using Tilicom.Persistence.Extensions;

namespace Tilicom.Presentation.SecurityHeaders.Builders
{
    internal sealed class ContentSecurityPolicyHeaderBuilder : SecurityHeadersBuilder
    {
        public const string HeaderName = "Content-Security-Policy";

        private ContentSecurityPolicyHeaderBuilder() : base()
        {
        }

        public static ContentSecurityPolicyHeaderBuilder Initialize() => new();

        public override string Build()
        {
            return string.Join(';', Policies.Select(item => $"{item.Key} {string.Join(' ', item.Value.Distinct())}"));
        }

        public override ContentSecurityPolicyHeaderBuilder WithOrigin(string name, string origin)
        {
            AddToDictionary(name, origin);

            return this;
        }

        public override ContentSecurityPolicyHeaderBuilder WithSelf(string name)
        {
            AddToDictionary(name, "'self'");

            return this;
        }

        public override ContentSecurityPolicyHeaderBuilder WithNone(string name)
        {
            AddToDictionary(name, "'none'");

            return this;
        }

        public ContentSecurityPolicyHeaderBuilder WithNonce(string name, string nonce)
        {
            AddToDictionary(name, $"'nonce-{nonce}'");

            return this;
        }

        public ContentSecurityPolicyHeaderBuilder With(string name)
        {
            _ = name.ThrowIfNullOrWhiteSpace();

            if (Policies.ContainsKey(name)) return this;

            Policies.Add(name, []);

            return this;
        }
    }
}
