using System.Globalization;
using System.Numerics;
using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Pillsgood.AdventOfCode.Common;

namespace Pillsgood.AdventOfCode.Tests;

public class InputReaderTests
{
    private ServiceProvider _serviceProvider;

    [OneTimeSetUp]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.AddInputConverters();
        _serviceProvider = services.BuildServiceProvider();
    }

    [OneTimeTearDown]
    public void Dispose()
    {
        _serviceProvider.Dispose();
    }

    private T Read<T>(string input, object[]? arguments = null)
    {
        var converter = _serviceProvider.GetRequiredService<InputConverterService>();
        return converter.Convert<T>(input, new InputArguments(arguments ?? []));
    }

    #region Scalars

    [Test]
    public void TestParseString()
    {
        Read<string>("hello world").Should().Be("hello world");
    }

    [Test]
    public void TestParseStringKeepsInnerNewLines()
    {
        Read<string>("abc\ndef\n").Should().Be("abc\ndef");
    }

    [Test]
    public void TestParseStringKeepsLeadingWhitespace()
    {
        Read<string>("  \n abc \r\n\n").Should().Be("  \n abc ");
    }

    [Test]
    public void TestParseEmptyString()
    {
        Read<string>("").Should().BeEmpty();
    }

    [Test]
    public void TestParseNumber()
    {
        Read<long>("123123").Should().Be(123123L);
    }

    [Test]
    public void TestParseNumberWithTrailingNewLine()
    {
        Read<int>("42\n").Should().Be(42);
    }

    [Test]
    public void TestParseNegativeNumber()
    {
        Read<int>("-17").Should().Be(-17);
    }

    [Test]
    public void TestParseBigInteger()
    {
        Read<BigInteger>("123456789012345678901234567890")
            .Should().Be(BigInteger.Parse("123456789012345678901234567890"));
    }

    [Test]
    public void TestParseDouble()
    {
        Read<double>("3.5", [CultureInfo.InvariantCulture]).Should().Be(3.5);
    }

    [Test]
    public void TestParseChar()
    {
        Read<char>("x").Should().Be('x');
    }

    [Test]
    public void TestNumberStyle()
    {
        Read<int>("11011011", [NumberStyles.BinaryNumber]).Should().Be(0b11011011);
    }

    [Test]
    public void TestNumberStyleHex()
    {
        Read<int>("ff", [NumberStyles.HexNumber]).Should().Be(0xff);
    }

    [Test]
    public void TestNumberStyleWithFormatProvider()
    {
        Read<decimal>("1.234,5", [NumberStyles.Number, new CultureInfo("de-DE")]).Should().Be(1234.5m);
    }

    [Test]
    public void TestInvalidNumberThrows()
    {
        var act = () => Read<int>("abc");
        act.Should().Throw<FormatException>();
    }

    [Test]
    public void TestObjectReturnsWholeInput()
    {
        Read<object>("abc").Should().Be("abc");
    }

    [Test]
    public void TestUnsupportedScalarTypeThrows()
    {
        var act = () => Read<Unsupported>("abc");
        act.Should().Throw<InvalidOperationException>();
    }

    #endregion

    #region Collections

    [Test]
    public void TestParseNumberList()
    {
        Read<List<int>>("1\n2").Should().BeEquivalentTo([1, 2]).And.BeOfType<List<int>>();
    }

    [Test]
    public void TestParseNumberArray()
    {
        Read<int[]>("1\n2").Should().BeEquivalentTo([1, 2]).And.BeOfType<int[]>();
    }

    [Test]
    public void TestParseStringArray()
    {
        Read<string[]>("abc\ndef\nghi").Should().Equal("abc", "def", "ghi").And.BeOfType<string[]>();
    }

    [Test]
    public void TestParseStringList()
    {
        Read<List<string>>("abc\ndef").Should().Equal("abc", "def");
    }

    [Test]
    public void TestCollectionPreservesOrder()
    {
        Read<int[]>("5\n3\n9\n1").Should().Equal(5, 3, 9, 1);
    }

    [Test]
    public void TestCollectionHandlesWindowsLineEndings()
    {
        Read<int[]>("1\r\n2\r\n3\r\n").Should().Equal(1, 2, 3);
    }

    [Test]
    public void TestCollectionIgnoresTrailingNewLine()
    {
        Read<string[]>("a\nb\n").Should().Equal("a", "b");
    }

    [Test]
    public void TestCollectionParsesNumbersWithSurroundingWhitespace()
    {
        Read<int[]>("  1 \n\t2\t").Should().Equal(1, 2);
    }

    [Test]
    public void TestCollectionKeepsLineWhitespace()
    {
        Read<string[]>("  a \r\n b").Should().Equal("  a ", " b");
    }

    [Test]
    public void TestCollectionAppliesStringSplitOptions()
    {
        Read<string[]>(" a \n\n b ", [StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries])
            .Should().Equal("a", "b");
    }

    [Test]
    public void TestStringSplitOptionsReachLinesInsideChains()
    {
        Read<HashSet<int>>("1\n\n2\n1", [StringSplitOptions.RemoveEmptyEntries]).Should().BeEquivalentTo([1, 2]);
    }

    [Test]
    public void TestCollectionKeepsBlankLinesForStrings()
    {
        Read<string[]>("a\n\nb").Should().Equal("a", "", "b");
    }

    [Test]
    public void TestParseEmptyCollection()
    {
        Read<int[]>("").Should().BeEmpty();
    }

    [Test]
    public void TestParseLongArray()
    {
        Read<long[]>("10000000000\n-5").Should().Equal(10000000000L, -5L);
    }

    [Test]
    public void TestParseCharArrayKeepsLineBreaks()
    {
        Read<char[]>("a\nb").Should().Equal('a', '\n', 'b');
    }

    [Test]
    public void TestParseCharArrayFromSingleLine()
    {
        Read<char[]>("abc\n").Should().Equal('a', 'b', 'c');
    }

    [Test]
    public void TestParseCharEnumerableIsWholeInput()
    {
        Read<IEnumerable<char>>("ab\ncd\n").Should().Equal("ab\ncd");
    }

    [Test]
    public void TestParseCharList()
    {
        Read<List<char>>("(()").Should().Equal('(', '(', ')').And.BeOfType<List<char>>();
    }

    [Test]
    public void TestParseHashSet()
    {
        Read<HashSet<int>>("1\n2\n2\n3").Should().BeEquivalentTo([1, 2, 3]).And.BeOfType<HashSet<int>>();
    }

    [Test]
    public void TestParseQueue()
    {
        Read<Queue<int>>("1\n2\n3").Should().Equal(1, 2, 3).And.BeOfType<Queue<int>>();
    }

    [Test]
    public void TestParseLinkedList()
    {
        Read<LinkedList<string>>("a\nb").Should().Equal("a", "b");
    }

    [Test]
    public void TestParseIEnumerable()
    {
        Read<IEnumerable<int>>("1\n2\n3").Should().Equal(1, 2, 3);
    }

    [Test]
    public void TestParseIReadOnlyList()
    {
        Read<IReadOnlyList<int>>("1\n2").Should().Equal(1, 2);
    }

    [Test]
    public void TestParseIList()
    {
        var list = Read<IList<string>>("a\nb");
        list.Should().Equal("a", "b");
        list.Add("c"); // must be a mutable list, not a fixed-size array
        list.Should().HaveCount(3);
    }

    [Test]
    public void TestParseICollection()
    {
        Read<ICollection<int>>("1\n2").Should().BeEquivalentTo([1, 2]);
    }

    [Test]
    public void TestParseIReadOnlyCollection()
    {
        Read<IReadOnlyCollection<int>>("1\n2").Should().BeEquivalentTo([1, 2]);
    }

    [Test]
    public void TestParseISet()
    {
        Read<ISet<int>>("1\n1\n2").Should().BeEquivalentTo([1, 2]);
    }

    [Test]
    public void TestParseIReadOnlySet()
    {
        Read<IReadOnlySet<string>>("a\nb\na").Should().BeEquivalentTo(["a", "b"]);
    }

    [Test]
    public void TestCollectionWithNumberStyle()
    {
        Read<int[]>("101\n111", [NumberStyles.BinaryNumber]).Should().Equal(0b101, 0b111);
    }

    [Test]
    public void TestCollectionWithFormatProvider()
    {
        Read<double[]>("1.5\n2.25", [CultureInfo.InvariantCulture]).Should().Equal(1.5, 2.25);
    }

    [Test]
    public void TestCollectionWithInvalidElementThrows()
    {
        var act = () => Read<int[]>("1\nx\n3");
        act.Should().Throw<FormatException>();
    }

    [Test]
    public void TestNonGenericCollectionThrows()
    {
        var act = () => Read<System.Collections.ArrayList>("1\n2");
        act.Should().Throw<InvalidOperationException>();
    }

    [Test]
    public void TestCollectionWithoutEnumerableConstructorThrows()
    {
        // A concrete collection type without an IEnumerable<T> constructor must fail with a clear error.
        var act = () => Read<NoEnumerableConstructorCollection>("1\n2");
        act.Should().Throw<InvalidOperationException>();
    }

    #endregion

    #region Custom converters

    private static T ReadWith<T>(Action<Configuration> configure, string input, params object[] arguments)
    {
        var services = new ServiceCollection();
        configure(new Configuration(services) { EntryAssembly = typeof(InputReaderTests).Assembly });
        services.AddInputConverters();
        using var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<InputConverterService>().Convert<T>(input, new InputArguments(arguments));
    }

    [Test]
    public void TestDelegateConverterChainsIntoCollections()
    {
        var points = ReadWith<HashSet<Point>>(cfg => cfg.AddInputConverter<string, Point>(Point.Parse), "1,2\n3,4\n1,2");
        points.Should().BeEquivalentTo([new Point(1, 2), new Point(3, 4)]);
    }

    [Test]
    public void TestUserConverterOverridesBuiltInChain()
    {
        // A direct string -> int[] converter is shorter than lines -> select(parse) -> array.
        var numbers = ReadWith<int[]>(cfg => cfg.AddInputConverter<string, int[]>(s => [.. s.Split(',').Select(int.Parse)]), "1,2,3");
        numbers.Should().Equal(1, 2, 3);
    }

    [Test]
    public void TestOpenGenericUserConverter()
    {
        var stack = ReadWith<Stack<int>>(cfg => cfg.AddInputConverter(typeof(ReverseStackConverter<>)), "1\n2\n3");
        stack.Should().Equal(1, 2, 3);
    }

    [Test]
    public void TestUserConverterReceivesArguments()
    {
        var value = ReadWith<Point>(cfg => cfg.AddInputConverter(new SeparatorPointConverter()), "1;2", ';');
        value.Should().Be(new Point(1, 2));
    }

    [Test]
    public void TestAmbiguousConversionThrows()
    {
        var act = () => ReadWith<Point>(cfg => cfg
            .AddInputConverter<string, Point>(Point.Parse)
            .AddInputConverter<string, Point>(Point.Parse), "1,2");
        act.Should().Throw<InvalidOperationException>().WithMessage("*Ambiguous*");
    }

    [Test]
    public void TestAddInputConverterRejectsNonConverterType()
    {
        var act = () => ReadWith<int>(cfg => cfg.AddInputConverter(typeof(string)), "1");
        act.Should().Throw<ArgumentException>();
    }

    #endregion

    public class NoEnumerableConstructorCollection : List<int>;

    public class Unsupported;

    public record Point(int X, int Y)
    {
        public static Point Parse(string s) => Parse(s, ',');

        public static Point Parse(string s, char separator)
        {
            var parts = s.Split(separator);
            return new Point(int.Parse(parts[0]), int.Parse(parts[1]));
        }
    }

    public class SeparatorPointConverter : IInputConverter<string, Point>
    {
        public int GetAffinity(InputArguments arguments) => arguments.Has<char>() ? 0 : -1;

        public Point Convert(string input, InputArguments arguments)
        {
            arguments.TryGet<char>(out var separator);
            return Point.Parse(input, separator);
        }
    }

    /// <summary>Builds a stack whose enumeration order matches the input order.</summary>
    public class ReverseStackConverter<T> : IInputConverter<IEnumerable<T>, Stack<T>>
    {
        public Stack<T> Convert(IEnumerable<T> input, InputArguments arguments) => new(input.Reverse());
    }
}