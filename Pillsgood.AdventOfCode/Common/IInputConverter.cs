namespace Pillsgood.AdventOfCode.Common;

/// <summary>
/// A single conversion step from <typeparamref name="TIn"/> to <typeparamref name="TOut"/>.
/// Steps are chained automatically: <c>Input.Get&lt;T&gt;()</c> finds the shortest chain of registered
/// converters from the puzzle input (<see cref="string"/>) to <c>T</c>.
/// </summary>
/// <remarks>
/// Converters may be closed types, instances, or open generic type definitions (e.g. <c>MyConverter&lt;T&gt;</c>),
/// whose type parameters are inferred from the conversion being resolved, including generic constraints.
/// A constructor parameter of type <see cref="IInputConverter{TIn,TOut}"/> is resolved as a conversion chain
/// itself, which allows higher-order converters such as one that converts every element of a sequence.
/// </remarks>
public interface IInputConverter<in TIn, out TOut>
{
    TOut Convert(TIn input, InputArguments arguments);

    /// <summary>
    /// Returns this converter's preference given the arguments passed to <c>Input.Get&lt;T&gt;(...)</c>.
    /// A negative value excludes the converter; among chains of equal length the highest total affinity wins.
    /// Resolved chains are cached per target type and argument types, so the result must only depend on
    /// which argument types are present, not on their values.
    /// </summary>
    int GetAffinity(InputArguments arguments) => 0;
}