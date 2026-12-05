using System.Diagnostics.CodeAnalysis;

namespace Pillsgood.AdventOfCode.Common;

/// <summary>
/// The arguments passed to <c>Input.Get&lt;T&gt;(...)</c>. Every converter in a chain receives all of them and
/// picks the ones relevant to it by type, e.g. <see cref="System.Globalization.NumberStyles"/> or
/// <see cref="IFormatProvider"/>.
/// </summary>
public sealed class InputArguments
{
    private readonly object[] _values;

    public InputArguments(params IEnumerable<object> values)
    {
        _values = [.. values];
    }

    public static InputArguments Empty { get; } = new();

    public IReadOnlyList<object> Values => _values;

    /// <summary>Gets the first argument assignable to <typeparamref name="T"/>.</summary>
    public bool TryGet<T>([MaybeNullWhen(false)] out T value)
    {
        foreach (var item in _values)
        {
            if (item is T match)
            {
                value = match;
                return true;
            }
        }

        value = default;
        return false;
    }

    public bool Has<T>() => TryGet<T>(out _);

    internal string TypeKey => string.Join(",", _values.Select(x => x.GetType().AssemblyQualifiedName));
}
