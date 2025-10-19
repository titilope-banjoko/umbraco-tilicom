using System.Runtime.CompilerServices;

namespace Tilicom.Persistence.Extensions
{
    public static class NullableExtensions
    {
        public static T ThrowIfNull<T>(
            this T? input, [CallerArgumentExpression(nameof(input))] string? description = null)
            where T : struct =>
            input ?? ThrowMustNotBeNull<T>(description);

        public static T ThrowIfNull<T>(
            this T? input, [CallerArgumentExpression(nameof(input))] string? description = null)
            where T : class =>
            input ?? ThrowMustNotBeNull<T>(description);

        private static T ThrowMustNotBeNull<T>(string? description) =>
            throw new InvalidOperationException($"{description} must not be null");

        public static string ThrowIfNullOrWhiteSpace(
            this string argument,
            string message = "",
            [CallerArgumentExpression(nameof(argument))] string paramName = "")
        {
            return argument
                    .ThrowIf(
                        value => string.IsNullOrWhiteSpace(value),
                        () => new ArgumentException(message ?? $"'{paramName}' cannot be null or whitespace.", paramName));
        }

        public static TValue ThrowIf<TValue, TException>(
            this TValue @this,
            Func<TValue, bool> condition,
            Func<TException> exceptionFunc)
            where TException : Exception
        {
            if (!condition(@this)) return @this;

            throw exceptionFunc.Invoke();
        }
    }
}
