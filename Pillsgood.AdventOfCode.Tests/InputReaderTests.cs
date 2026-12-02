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
        var inputReader = _serviceProvider.GetRequiredService<IPuzzleInputReader>();
        using var reader = new StringReader(input);
        return inputReader.Read<T>(reader, arguments);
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
    public void TestParseStringTrimsSurroundingWhitespace()
    {
        Read<string>("  \n abc \n\n").Should().Be("abc");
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
    public void TestUnsupportedScalarTypeThrows()
    {
        var act = () => Read<object>("abc");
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
    public void TestCollectionTrimsLines()
    {
        Read<int[]>("  1 \n\t2\t").Should().Equal(1, 2);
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
    public void TestParseCharArrayFromLines()
    {
        Read<char[]>("a\nb").Should().Equal('a', 'b');
    }

    [Test]
    public void TestParseCharArrayFromSingleLine()
    {
        Read<char[]>("abc\n").Should().Equal('a', 'b', 'c');
    }

    [Test]
    public void TestParseCharArrayFlattensMultipleLines()
    {
        Read<char[]>("ab\ncd").Should().Equal('a', 'b', 'c', 'd');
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

    public class NoEnumerableConstructorCollection : List<int>;
}