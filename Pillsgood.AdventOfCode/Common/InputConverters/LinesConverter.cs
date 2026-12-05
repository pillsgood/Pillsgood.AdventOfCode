namespace Pillsgood.AdventOfCode.Common.InputConverters;

/// <summary>
/// Splits the input into lines, applying a <see cref="StringSplitOptions"/> argument if given (e.g.
/// <see cref="StringSplitOptions.TrimEntries"/>). Lines are not trimmed by default. Declared as
/// <see cref="IEnumerable{T}"/> so that materializing into a specific collection (e.g. a mutable list for
/// <see cref="IList{T}"/>) is left to the collection converters.
/// </summary>
public sealed class LinesConverter : IInputConverter<string, IEnumerable<string>>
{
    private static readonly string[] _separators = ["\r\n", "\n"];

    public IEnumerable<string> Convert(string input, InputArguments arguments)
    {
        arguments.TryGet<StringSplitOptions>(out var options);
        return input.Length == 0 ? [] : input.Split(_separators, options);
    }
}