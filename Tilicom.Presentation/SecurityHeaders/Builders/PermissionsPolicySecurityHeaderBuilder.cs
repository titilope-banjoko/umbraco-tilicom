using Tilicom.Persistence.Extensions;

namespace Tilicom.Presentation.SecurityHeaders.Builders
{
    internal sealed class PermissionsPolicySecurityHeaderBuilder : SecurityHeadersBuilder
    {
        public const string HeaderName = "Permissions-Policy";

        private PermissionsPolicySecurityHeaderBuilder() : base()
        {
        }

        public static PermissionsPolicySecurityHeaderBuilder Initialize() => new();

        public override PermissionsPolicySecurityHeaderBuilder WithSelf(string name)
        {
            AddToDictionary(name, "self");

            return this;
        }

        public override PermissionsPolicySecurityHeaderBuilder WithNone(string name)
        {
            _ = name.ThrowIfNullOrWhiteSpace();

            if (Policies.ContainsKey(name))
            {
                Policies[name] = new List<string>();
                return this;
            }

            Policies.Add(name, new List<string> { });

            return this;
        }

        public override PermissionsPolicySecurityHeaderBuilder WithOrigin(string name, string origin)
        {
            AddToDictionary(name, $"\"{origin}\"");

            return this;
        }

        public override string Build()
        {
            return string.Join(',', Policies.Select(item => $"{item.Key}=({string.Join(' ', item.Value.Distinct())})"));
        }
    }
}
