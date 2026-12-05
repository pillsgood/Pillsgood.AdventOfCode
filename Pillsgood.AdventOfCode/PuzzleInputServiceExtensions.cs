using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Pillsgood.AdventOfCode.Common;

namespace Pillsgood.AdventOfCode;

public static class PuzzleInputServiceExtensions
{
    extension(IPuzzleInputService inputService)
    {
        /// <summary>
        /// Gets the puzzle input converted to <typeparamref name="T"/> through a chain of registered converters.
        /// Each converter picks the <paramref name="arguments"/> relevant to it by type
        /// (e.g. <see cref="System.Globalization.NumberStyles"/>, <see cref="IFormatProvider"/>).
        /// </summary>
        public T Get<T>(params object[] arguments)
        {
            var date = MetadataResolver.ResolveDate(new StackTrace());

            using var stream = inputService.GetInputStreamAsync(date).GetAwaiter().GetResult();
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return Convert<T>(reader.ReadToEnd(), arguments);
        }

        /// <inheritdoc cref="Get{T}"/>
        public async ValueTask<T> GetAsync<T>(params object[] arguments)
        {
            var date = MetadataResolver.ResolveDate(new StackTrace());

            await using var stream = await inputService.GetInputStreamAsync(date);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            return Convert<T>(await reader.ReadToEndAsync(), arguments);
        }
    }

    private static T Convert<T>(string input, object[] arguments)
    {
        var converter = Locator.Current.GetRequiredService<InputConverterService>();
        return converter.Convert<T>(input, new InputArguments(arguments));
    }
}
