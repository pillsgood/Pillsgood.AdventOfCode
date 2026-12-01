using System.Reflection;

namespace Pillsgood.AdventOfCode.Common.InputConverters;

/// <summary>
/// Converts to <c>TElement[]</c>.
/// </summary>
public class ArrayCollectionConverter<TCollection, TElement> : ICollectionConverter<TCollection, TElement>
    where TCollection : IEnumerable<TElement>
{
    public int GetAffinity(IEnumerable<TElement> input, object[]? arguments)
    {
        return typeof(TCollection) == typeof(TElement[]) ? 10 : 0;
    }

    public TCollection Convert(IEnumerable<TElement> input, object[]? arguments)
    {
        TElement[] array = [.. input];
        return (TCollection)(object)array;
    }
}

/// <summary>
/// Converts to collection interfaces (e.g. <see cref="IEnumerable{T}"/>, <see cref="IReadOnlyList{T}"/>,
/// <see cref="IList{T}"/>, <see cref="ISet{T}"/>) by materializing into a suitable concrete collection.
/// </summary>
public class InterfaceCollectionConverter<TCollection, TElement> : ICollectionConverter<TCollection, TElement>
    where TCollection : IEnumerable<TElement>
{
    public int GetAffinity(IEnumerable<TElement> input, object[]? arguments)
    {
        if (!typeof(TCollection).IsInterface) return 0;
        if (typeof(List<TElement>).IsAssignableTo(typeof(TCollection))) return 5;
        if (typeof(HashSet<TElement>).IsAssignableTo(typeof(TCollection))) return 5;
        return 0;
    }

    public TCollection Convert(IEnumerable<TElement> input, object[]? arguments)
    {
        if (typeof(List<TElement>).IsAssignableTo(typeof(TCollection)))
        {
            return (TCollection)(object)input.ToList();
        }

        if (typeof(HashSet<TElement>).IsAssignableTo(typeof(TCollection)))
        {
            return (TCollection)(object)input.ToHashSet();
        }

        throw new InvalidOperationException($"'{typeof(TCollection)}' is not a supported collection interface.");
    }
}

/// <summary>
/// Converts to any concrete collection type with a public constructor accepting an <see cref="IEnumerable{T}"/>
/// (e.g. <see cref="List{T}"/>, <see cref="HashSet{T}"/>, <see cref="Queue{T}"/>).
/// </summary>
public class ReflectionCollectionConverter<TCollection, TElement> : ICollectionConverter<TCollection, TElement>
    where TCollection : IEnumerable<TElement>
{
    private readonly ConstructorInfo? _constructor;

    public ReflectionCollectionConverter()
    {
        if (typeof(TCollection).IsAbstract) return;

        _constructor = typeof(TCollection).GetConstructors()
            .FirstOrDefault(x => x.GetParameters() is [var pi] && pi.ParameterType == typeof(IEnumerable<TElement>));
    }

    public int GetAffinity(IEnumerable<TElement> input, object[]? arguments)
    {
        return _constructor != null ? 1 : 0;
    }

    public TCollection Convert(IEnumerable<TElement> input, object[]? arguments)
    {
        if (_constructor == null)
        {
            throw new InvalidOperationException(
                $"'{typeof(TCollection)}' has no public constructor accepting '{typeof(IEnumerable<TElement>)}'.");
        }

        return (TCollection)_constructor.Invoke([input]);
    }
}