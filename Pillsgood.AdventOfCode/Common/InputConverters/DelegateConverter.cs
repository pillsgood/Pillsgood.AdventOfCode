namespace Pillsgood.AdventOfCode.Common.InputConverters;

internal sealed class DelegateConverter<TIn, TOut> : IInputConverter<TIn, TOut>
{
    private readonly Func<TIn, TOut> _convert;

    public DelegateConverter(Func<TIn, TOut> convert)
    {
        _convert = convert;
    }

    public TOut Convert(TIn input, InputArguments arguments) => _convert(input);
}