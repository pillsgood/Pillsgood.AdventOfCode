namespace Pillsgood.AdventOfCode.Common.InputConverters;

internal sealed class ChainConverter<TIn, TOut> : IInputConverter<TIn, TOut>
{
    private readonly Func<object?, InputArguments, object?> _invoke;

    public ChainConverter(Func<object?, InputArguments, object?> invoke)
    {
        _invoke = invoke;
    }

    public TOut Convert(TIn input, InputArguments arguments) => (TOut)_invoke(input, arguments)!;
}