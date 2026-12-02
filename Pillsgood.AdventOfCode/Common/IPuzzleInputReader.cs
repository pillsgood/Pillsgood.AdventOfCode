using System.Collections;
using System.Text;
using Microsoft.Extensions.DependencyInjection;

namespace Pillsgood.AdventOfCode.Common;

public interface IPuzzleInputReader
{
    T Read<T>(TextReader reader, object[]? arguments = null);
}

internal sealed class PuzzleInputReader : IPuzzleInputReader
{
    private readonly IServiceProvider _serviceProvider;

    public PuzzleInputReader(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IEnumerable<string> ReadLines(TextReader reader)
    {
        while (reader.ReadLine() is { } line)
        {
            yield return line.Trim();
        }
    }


    public T Read<T>(TextReader reader, object[]? arguments)
    {
        var expectedType = typeof(T);

        // string implements IEnumerable<char>, but it should always be read as the whole input text.
        if (expectedType != typeof(string) && expectedType.IsAssignableTo(typeof(IEnumerable)))
        {
            var elementType = GetElementType(expectedType)
                              ?? throw new InvalidOperationException(
                                  $"Cannot determine the element type of '{expectedType}'. Use a generic collection type such as List<T> or T[].");

            var inputStream = ReadLines(reader);

            // Char collections take every character of every line, rather than requiring one character per line.
            if (elementType == typeof(char))
            {
                inputStream = inputStream.SelectMany(line => line.Select(c => c.ToString()));
            }

            var converter = _serviceProvider.GetRequiredService(typeof(ICollectionConverterService<,>).MakeGenericType(typeof(T), elementType));

            return ((ICollectionConverterService<T>)converter).Convert(inputStream, arguments);
        }
        else
        {
            var text = reader.ReadToEnd().Trim();
            var converter = _serviceProvider.GetRequiredService<IConverterService<T>>();
            return converter.Convert(text, arguments);
        }
    }

    private static Type? GetElementType(Type collectionType)
    {
        if (collectionType.IsArray)
        {
            return collectionType.GetElementType();
        }

        static bool IsGenericEnumerable(Type type) => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IEnumerable<>);

        // GetInterfaces() does not include the type itself, so IEnumerable<T> needs to be checked directly.
        var enumerableType = IsGenericEnumerable(collectionType)
            ? collectionType
            : collectionType.GetInterfaces().FirstOrDefault(IsGenericEnumerable);

        return enumerableType?.GetGenericArguments()[0];
    }
}