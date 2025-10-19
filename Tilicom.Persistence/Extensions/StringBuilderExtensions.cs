using System.Text;

namespace Tilicom.Persistence.Extensions
{
    public static class StringBuilderExtensions
    {
        public static StringBuilder TryAppendLine(this StringBuilder builder, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return builder;

            return builder
                    .ThrowIfNull()
                    .AppendLine(value);
        }
    }
}
