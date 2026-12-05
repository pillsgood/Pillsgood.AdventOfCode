using System.Reflection;

namespace Pillsgood.AdventOfCode.Common.InputConverters;

/// <summary>
/// Builds any concrete collection with a public constructor accepting an <see cref="IEnumerable{T}"/>
/// (e.g. <see cref="Queue{T}"/>, <see cref="LinkedList{T}"/>).
/// </summary>
public sealed class ConstructorCollectionConverter<TCollection, T> : IInputConverter<IEnumerable<T>, TCollection>
    where TCollection : IEnumerable<T>
{
    private static readonly ConstructorInfo? _constructor = typeof(TCollection).IsAbstract
        ? null
        : typeof(TCollection).GetConstructor([typeof(IEnumerable<T>)]);

    public int GetAffinity(InputArguments arguments) => _constructor is null ? -1 : 0;

    public TCollection Convert(IEnumerable<T> input, InputArguments arguments)
    {
        return (TCollection)_constructor!.Invoke([input]);
    }
}