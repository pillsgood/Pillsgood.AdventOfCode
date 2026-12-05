namespace Pillsgood.AdventOfCode.Common.InputConverters;

public sealed class HashSetConverter<T> : IInputConverter<IEnumerable<T>, HashSet<T>>
{
    public int GetAffinity(InputArguments arguments) => 1;

    public HashSet<T> Convert(IEnumerable<T> input, InputArguments arguments) => [.. input];
}