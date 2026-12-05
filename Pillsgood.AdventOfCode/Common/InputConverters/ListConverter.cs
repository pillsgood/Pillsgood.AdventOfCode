namespace Pillsgood.AdventOfCode.Common.InputConverters;

/// <summary>Preferred for collection interfaces that <see cref="List{T}"/> implements.</summary>
public sealed class ListConverter<T> : IInputConverter<IEnumerable<T>, List<T>>
{
    public int GetAffinity(InputArguments arguments) => 2;

    public List<T> Convert(IEnumerable<T> input, InputArguments arguments) => [.. input];
}