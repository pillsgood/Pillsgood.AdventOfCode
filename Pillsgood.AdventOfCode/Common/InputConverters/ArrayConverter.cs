namespace Pillsgood.AdventOfCode.Common.InputConverters;

public sealed class ArrayConverter<T> : IInputConverter<IEnumerable<T>, T[]>
{
    public int GetAffinity(InputArguments arguments) => 1;

    public T[] Convert(IEnumerable<T> input, InputArguments arguments) => [.. input];
}