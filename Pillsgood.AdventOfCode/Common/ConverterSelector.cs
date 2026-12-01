namespace Pillsgood.AdventOfCode.Common;

internal static class ConverterSelector
{
    /// <summary>
    /// Picks the converter with the highest positive affinity. Converters reporting an affinity of zero
    /// or less are considered unable to handle the input and are never selected.
    /// </summary>
    public static IInputConverter<TSource, TDestination> Select<TSource, TDestination>(
        IEnumerable<IInputConverter<TSource, TDestination>> converters,
        TSource input,
        object[]? arguments)
    {
        IInputConverter<TSource, TDestination>? best = null;
        var bestAffinity = 0;

        foreach (var converter in converters)
        {
            var affinity = converter.GetAffinity(input, arguments);
            if (affinity > bestAffinity)
            {
                best = converter;
                bestAffinity = affinity;
            }
        }

        return best ?? throw new InvalidOperationException(
            $"No input converter is able to convert '{typeof(TSource)}' to '{typeof(TDestination)}'.");
    }
}
