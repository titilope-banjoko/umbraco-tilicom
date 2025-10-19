using Tilicom.Persistence.Extensions;

namespace Tilicom.Presentation.SecurityHeaders.Builders
{
    internal abstract class SecurityHeadersBuilder
    {
        protected readonly Dictionary<string, List<string>> Policies;

        protected SecurityHeadersBuilder()
        {
            Policies = [];
        }

        public abstract SecurityHeadersBuilder WithSelf(string name);

        public abstract SecurityHeadersBuilder WithNone(string name);

        public abstract SecurityHeadersBuilder WithOrigin(string name, string origin);

        public abstract string Build();

        protected void AddToDictionary(string key, string value)
        {
            _ = key.ThrowIfNullOrWhiteSpace();
            _ = value.ThrowIfNullOrWhiteSpace();

            if (Policies.TryGetValue(key, out List<string>? val))
            {
                val.Add(value);
                return;
            }

            Policies.Add(key, [value]);
        }
    }
}
