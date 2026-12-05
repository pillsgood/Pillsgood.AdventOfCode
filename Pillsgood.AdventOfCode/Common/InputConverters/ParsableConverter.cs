namespace Pillsgood.AdventOfCode.Common.InputConverters;

/// <summary>Parses any <see cref="IParsable{TSelf}"/>, using an <see cref="IFormatProvider"/> argument if given.</summary>
public sealed class ParsableConverter<T> : IInputConverter<string, T> where T : IParsable<T>
{
    public T Convert(string input, InputArguments arguments)
    {
        arguments.TryGet<IFormatProvider>(out var provider);
        return T.Parse(input, provider);
    }
}