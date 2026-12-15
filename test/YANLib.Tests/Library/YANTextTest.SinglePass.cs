using System.Collections;
using System.Collections.Concurrent;

namespace YANLib.Tests.Library;

// A sequence that can be enumerated only once: a second GetEnumerator call throws, so a helper that reads its input twice
// (for example Any() and then Select) fails the test. It hides its count, so helpers cannot skip the enumeration.
internal sealed class OnceOnlyEnumerable<T>(params T[] items) : IEnumerable<T>
{
    private int _enumerations;

    public int Enumerations => _enumerations;

    public IEnumerator<T> GetEnumerator()
    {
        if (Interlocked.Increment(ref _enumerations) > 1)
        {
            throw new InvalidOperationException("The sequence was enumerated more than once.");
        }

        return ((IEnumerable<T>)items).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

public partial class YANTextTest
{
    #region SinglePass

    // A consuming enumerable that holds the given strings and is complete, so it ends after them.
    private static IEnumerable<string?> Consuming(params string?[] items)
    {
        var collection = new BlockingCollection<string?>();

        foreach (var item in items)
        {
            collection.Add(item);
        }

        collection.CompleteAdding();

        return collection.GetConsumingEnumerable();
    }

    [Fact]
    public void Lowers_ConsumingEnumerable_KeepsEveryElement_SinglePass()
    {
        // Arrange (8.x called Any(), which consumed "A", and then enumerated again)
        var input = Consuming("A", "B");

        // Act
        var result = input.Lowers()?.ToList();

        // Assert
        Assert.Equal(["a", "b"], result);
    }

    [Fact]
    public void CollectionHelpers_OnceOnlySource_EnumerateItOnce_SinglePass()
    {
        // Arrange & Act & Assert (each source throws if it is enumerated a second time)
        Assert.Equal(["Hello World"], new OnceOnlyEnumerable<string?>("hello world").Titles());
        Assert.Equal(["Hello world"], new OnceOnlyEnumerable<string?>("hello WORLD").Capitalizes());
        Assert.Equal(["a b"], new OnceOnlyEnumerable<string?>(" a   b ").CleanSpaces());
        Assert.Equal(["John Doe"], new OnceOnlyEnumerable<string?>("john  doe").FormatNames());
        Assert.Equal(["ab"], new OnceOnlyEnumerable<string?>("a1b").FilterAlphabetics());
        Assert.Equal(["1"], new OnceOnlyEnumerable<string?>("a1b").FilterNumbers());
        Assert.Equal(["a1b"], new OnceOnlyEnumerable<string?>("a-1-b").FilterAlphanumerics());
        Assert.Equal(["abc"], new OnceOnlyEnumerable<string?>("ABC").Lowers());
        Assert.Equal(["abc"], new OnceOnlyEnumerable<string?>("ABC").LowerInvariants());
        Assert.Equal(["ABC"], new OnceOnlyEnumerable<string?>("abc").Uppers());
        Assert.Equal(["ABC"], new OnceOnlyEnumerable<string?>("abc").UpperInvariants());
        Assert.Equal(["helloWorld"], new OnceOnlyEnumerable<string?>("hello world").CamelCases());
        Assert.Equal(["hello_world"], new OnceOnlyEnumerable<string?>("hello world").SnakeLowerCases());
        Assert.Equal(['a', 'b'], new OnceOnlyEnumerable<char>('A', 'B').Lowers());
        Assert.Equal(new char?[] { 'A', null }, new OnceOnlyEnumerable<char?>('a', null).Uppers());
    }

    [Fact]
    public void PredicateHelpers_OnceOnlySource_EnumerateItOnce_SinglePass()
    {
        // Arrange & Act & Assert
        Assert.True(new OnceOnlyEnumerable<string?>(null, null).AllNull());
        Assert.True(new OnceOnlyEnumerable<string?>("a", null).AnyNull());
        Assert.True(new OnceOnlyEnumerable<string?>("a", "b").AllNotNullEmpty());
        Assert.True(new OnceOnlyEnumerable<string?>(" ", "b").AnyNullWhiteSpace());
        Assert.True(new OnceOnlyEnumerable<string?>("a", "A").AllEqualsIgnoreCase());
        Assert.True(new OnceOnlyEnumerable<string?>("a", "b").AllNotEqualsIgnoreCase());
        Assert.True(new OnceOnlyEnumerable<char>('1', '2').AllNumber());
        Assert.True(new OnceOnlyEnumerable<char>('a', '2').AnyNumber());
        Assert.True(new OnceOnlyEnumerable<char>('a', 'A').AllEqualsIgnoreCase());
        Assert.True(new OnceOnlyEnumerable<char>('a', 'A').AnyEqualsIgnoreCase());
        Assert.False(new OnceOnlyEnumerable<char>('a', 'A').AllNotEqualsIgnoreCase());
        Assert.True(new OnceOnlyEnumerable<char>('a', 'b').AnyNotEqualsIgnoreCase());
        Assert.True(new OnceOnlyEnumerable<char?>('a', null).AnyNullEmpty());
        Assert.True(new OnceOnlyEnumerable<char?>('x', 'X').AllEqualsIgnoreCase());
        Assert.True(new OnceOnlyEnumerable<char?>(null, 'x').AnyNotEqualsIgnoreCase());
    }

    [Fact]
    public void CollectionHelpers_EmptyOnceOnlySource_KeepTheirEmptyContract_SinglePass()
    {
        // Arrange
        var input = new OnceOnlyEnumerable<string?>();

        // Act
        var result = input.Lowers();

        // Assert (an empty input is returned as is, read once to find that it is empty)
        Assert.Same(input, result);
        Assert.Equal(1, input.Enumerations);
        Assert.False(new OnceOnlyEnumerable<string?>().AllNull());
        Assert.False(new OnceOnlyEnumerable<char>().AnyNumber());
        Assert.False(new OnceOnlyEnumerable<char>().AllEqualsIgnoreCase());
        Assert.False(new OnceOnlyEnumerable<char?>().AllNotEqualsIgnoreCase());
    }

    [Fact]
    public void Lowers_LazySource_ReadsOnlyTheFirstElementBeforeEnumeration_SinglePass()
    {
        // Arrange
        var read = 0;

        IEnumerable<string?> Source()
        {
            read++;

            yield return "A";

            read++;

            yield return "B";
        }

        // Act
        var result = Source().Lowers();
        var readBeforeEnumeration = read;
        var items = result?.ToList();

        // Assert
        Assert.Equal(1, readBeforeEnumeration);
        Assert.Equal(["a", "b"], items);
        Assert.Equal(2, read);
    }

    #endregion
}
