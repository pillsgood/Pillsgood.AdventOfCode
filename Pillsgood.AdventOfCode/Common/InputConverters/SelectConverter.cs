namespace Pillsgood.AdventOfCode.Common.InputConverters;

/// <summary>Converts every element of a sequence with another (resolved) conversion chain.</summary>
public sealed class SelectConverter<TIn, TOut> : IInputConverter<IEnumerable<TIn>, IEnumerable<TOut>>
{
    private readonly IInputConverter<TIn, TOut> _element;

    public SelectConverter(IInputConverter<TIn, TOut> element)
    {
        _element = element;
    }

    public IEnumerable<TOut> Convert(IEnumerable<TIn> input, InputArguments arguments)
    {
        return [.. input.Select(x => _element.Convert(x, arguments))];
    }
}