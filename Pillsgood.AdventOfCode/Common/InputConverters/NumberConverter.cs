using System.Globalization;
using System.Numerics;

namespace Pillsgood.AdventOfCode.Common.InputConverters;

/// <summary>
/// Parses any <see cref="INumber{TSelf}"/> with a <see cref="NumberStyles"/> argument (and an optional
/// <see cref="IFormatProvider"/>). Only applicable when a <see cref="NumberStyles"/> argument is given.
/// </summary>
public sealed class NumberConverter<T> : IInputConverter<string, T> where T : INumber<T>
{
    public int GetAffinity(InputArguments arguments) => arguments.Has<NumberStyles>() ? 1 : -1;

    public T Convert(string input, InputArguments arguments)
    {
        arguments.TryGet<NumberStyles>(out var style);
        arguments.TryGet<IFormatProvider>(out var provider);
        return T.Parse(input, style, provider);
    }
}