using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Immutable;

namespace YANLib.Tests.Library;

public partial class YANEnumerableTest
{
    #region SinglePass

    // 8.x checked emptiness with Any() and then enumerated the source again, so these sources threw on the second enumeration and a
    // BlockingCollection<T>.GetConsumingEnumerable() source lost its first item.

    [Fact]
    public void Conversions_SinglePassSource_EnumerateItOnce_Enumerable()
    {
        // Act
        var array = new EnumerableOnce<object?>("1", 2, "3").ToArray<int>();
        var list = new EnumerableOnce<object?>("1", 2, "3").ToList<int>();
        var set = new EnumerableOnce<object?>("1", 2, 2).ToHashSet<int>();
        var dictionary = new EnumerableOnce<object?>(new TestItem { Id = 1, Name = "a" }, new TestItem { Id = 2, Name = "b" })
            .ToDictionary<TestItem, int, string?, int, string?>(x => x.Id, x => x.Name);
        var merged = new EnumerableOnce<object?>(new TestItem { Id = 1, Name = "a" }, new TestItem { Id = 1, Name = "b" })
            .ToDictionary<TestItem, int, string?, int, string?>(x => x.Id, x => x.Name, (x, y) => x + y);
        var lookup = new EnumerableOnce<object?>(new TestItem { Id = 1, Name = "a" }, new TestItem { Id = 1, Name = "b" })
            .ToLookup<TestItem, int, string?, int, string?>(x => x.Id, x => x.Name);

        // Assert
        Assert.Equal([1, 2, 3], array.ToArray());
        Assert.Equal([1, 2, 3], list.ToArray());
        Assert.Equal([1, 2], set.Order());
        Assert.Equal("b", dictionary[2]);
        Assert.Equal("ab", merged[1]);
        Assert.Equal(["a", "b"], lookup[1]);
    }

    [Fact]
    public void ImmutableConversions_SinglePassSource_EnumerateItOnce_ImmutableEnumerable()
    {
        // Act
        var array = new EnumerableOnce<object?>("1", 2, "3").ToImmutableArray<int>();
        var list = new EnumerableOnce<object?>("1", 2, "3").ToImmutableList<int>();
        var set = new EnumerableOnce<object?>("1", 2, 2).ToImmutableHashSet<int>();
        var stack = new EnumerableOnce<object?>("1", 2, "3").ToImmutableStack<int>();
        var queue = new EnumerableOnce<object?>("1", 2, "3").ToImmutableQueue<int>();
        var sortedSet = new EnumerableOnce<object?>("3", 1, "2").ToImmutableSortedSet<int>();
        var dictionary = new EnumerableOnce<object?>(new TestItem { Id = 1, Name = "a" }).ToImmutableDictionary<TestItem, int, string?, int, string?>(x => x.Id, x => x.Name);
        var mergedDictionary = new EnumerableOnce<object?>(new TestItem { Id = 1, Name = "a" }, new TestItem { Id = 1, Name = "b" })
            .ToImmutableDictionary<TestItem, int, string?, int, string?>(x => x.Id, x => x.Name, (x, y) => x + y);
        var sortedDictionary = new EnumerableOnce<object?>(new TestItem { Id = 2, Name = "b" }, new TestItem { Id = 1, Name = "a" })
            .ToImmutableSortedDictionary<TestItem, int, string?, int, string?>(x => x.Id, x => x.Name);
        var mergedSortedDictionary = new EnumerableOnce<object?>(new TestItem { Id = 1, Name = "a" }, new TestItem { Id = 1, Name = "b" })
            .ToImmutableSortedDictionary<TestItem, int, string?, int, string?>(x => x.Id, x => x.Name, (x, y) => x + y);

        // Assert
        Assert.Equal([1, 2, 3], array.ToArray());
        Assert.Equal([1, 2, 3], list.ToArray());
        Assert.Equal([1, 2], set.Order());
        Assert.Equal([3, 2, 1], stack.ToArray());
        Assert.Equal([1, 2, 3], queue.ToArray());
        Assert.Equal([1, 2, 3], sortedSet.ToArray());
        Assert.Equal("a", dictionary[1]);
        Assert.Equal("ab", mergedDictionary[1]);
        Assert.Equal([1, 2], sortedDictionary.Keys);
        Assert.Equal("ab", mergedSortedDictionary[1]);
    }

    [Fact]
    public void Conversions_NonGenericSinglePassSource_EnumerateItOnce_Enumerable()
    {
        // Act
        var array = new NonGenericEnumerableOnce("1", 2).ToArray<int>();
        var list = new NonGenericEnumerableOnce("1", 2).ToList<int>();
        var set = new NonGenericEnumerableOnce("1", 2).ToHashSet<int>();
        var immutableArray = new NonGenericEnumerableOnce("1", 2).ToImmutableArray<int>();
        var immutableList = new NonGenericEnumerableOnce("1", 2).ToImmutableList<int>();
        var immutableSet = new NonGenericEnumerableOnce("1", 2).ToImmutableHashSet<int>();
        var stack = new NonGenericEnumerableOnce("1", 2).ToImmutableStack<int>();
        var queue = new NonGenericEnumerableOnce("1", 2).ToImmutableQueue<int>();
        var sortedSet = new NonGenericEnumerableOnce("2", 1).ToImmutableSortedSet<int>();

        // Assert
        Assert.Equal([1, 2], array.ToArray());
        Assert.Equal([1, 2], list.ToArray());
        Assert.Equal([1, 2], set.Order());
        Assert.Equal([1, 2], immutableArray.ToArray());
        Assert.Equal([1, 2], immutableList.ToArray());
        Assert.Equal([1, 2], immutableSet.Order());
        Assert.Equal([2, 1], stack.ToArray());
        Assert.Equal([1, 2], queue.ToArray());
        Assert.Equal([1, 2], sortedSet.ToArray());
    }

    [Fact]
    public void Conversions_EmptySinglePassSource_ReturnEmptyCollections_Enumerable()
    {
        // Act and Assert (an empty source still gives an empty result, enumerated once)
        Assert.Empty(new EnumerableOnce<object?>().ToArray<int>());
        Assert.Empty(new EnumerableOnce<object?>().ToList<int>());
        Assert.Empty(new EnumerableOnce<object?>().ToHashSet<int>());
        Assert.Empty(new EnumerableOnce<object?>().ToDictionary<TestItem, int, string?, int, string?>(x => x.Id, x => x.Name));
        Assert.Empty(new EnumerableOnce<object?>().ToLookup<TestItem, int, string?, int, string?>(x => x.Id, x => x.Name));
        Assert.True(new EnumerableOnce<object?>().ToImmutableArray<int>().IsEmpty);
        Assert.Same(ImmutableList<int>.Empty, new EnumerableOnce<object?>().ToImmutableList<int>());
        Assert.True(new EnumerableOnce<object?>().ToImmutableStack<int>().IsEmpty);
        Assert.True(new EnumerableOnce<object?>().ToImmutableQueue<int>().IsEmpty);
        Assert.Same(ImmutableDictionary<int, string?>.Empty, new EnumerableOnce<object?>().ToImmutableDictionary<TestItem, int, string?, int, string?>(x => x.Id, x => x.Name));
        Assert.Same(ImmutableSortedDictionary<int, string?>.Empty, new EnumerableOnce<object?>().ToImmutableSortedDictionary<TestItem, int, string?, int, string?>(x => x.Id, x => x.Name));
    }

    [Fact]
    public void ToListAndToImmutableArray_ConsumingEnumerable_KeepTheFirstItem_Enumerable()
    {
        // Arrange
        using var list = new BlockingCollection<object?> { 1, 2, 3 };
        using var array = new BlockingCollection<object?> { 1, 2, 3 };

        list.CompleteAdding();
        array.CompleteAdding();

        // Act
        var listResult = list.GetConsumingEnumerable().ToList<int>();
        var arrayResult = array.GetConsumingEnumerable().ToImmutableArray<int>();

        // Assert (8.x lost the item that Any() consumed)
        Assert.Equal([1, 2, 3], listResult.ToArray());
        Assert.Equal([1, 2, 3], arrayResult.ToArray());
    }

    [Fact]
    public void ToArray_Generator_RunsOnce_Enumerable()
    {
        // Arrange
        var runs = 0;

        IEnumerable<object?> Generate()
        {
            runs++;

            yield return 1;
            yield return "2";
        }

        // Act
        var result = Generate().ToArray<int>();

        // Assert
        Assert.Equal([1, 2], result.ToArray());
        Assert.Equal(1, runs);
    }

    #endregion

    #region ImmutableStackOrder

    [Fact]
    public void ToImmutableStack_ImmutableStackSource_KeepsItsOrder_ImmutableEnumerable()
    {
        // Arrange
        var objects = ImmutableStack.Create<object?>(1, 2, 3);
        var ints = ImmutableStack.Create(1, 2, 3);
        var strings = ImmutableStack.Create("1", "2", "3");

        // Act
        var fromObjects = objects.ToImmutableStack<int>();
        var fromInts = ints.ToImmutableStack<long>();
        var fromStrings = strings.ToImmutableStack<int>();

        // Assert (8.x reversed a stack source: ImmutableStack.Create<object?>(1, 2, 3).ToImmutableStack<int>().Peek() was 1)
        Assert.Equal(3, fromObjects.Peek());
        Assert.Equal([3, 2, 1], fromObjects.ToArray());
        Assert.Equal([3L, 2L, 1L], fromInts.ToArray());
        Assert.Equal([3, 2, 1], fromStrings.ToArray());
    }

    [Fact]
    public void ToImmutableStack_SequenceSource_PushesInOrder_ImmutableEnumerable()
    {
        // Arrange
        IEnumerable<object?> list = new List<object?> { 1, 2, 3 };

        // Act
        var result = list.ToImmutableStack<int>();

        // Assert (any other source is pushed in order, so its last element is the top)
        Assert.Equal(3, result.Peek());
        Assert.Equal([3, 2, 1], result.ToArray());
    }

    #endregion

    /// <summary>
    /// A sequence that throws when it is enumerated a second time.
    /// </summary>
    private sealed class EnumerableOnce<T>(params T[] items) : IEnumerable<T>
    {
        private bool _enumerated;

        public IEnumerator<T> GetEnumerator()
        {
            if (_enumerated)
            {
                throw new InvalidOperationException("The sequence was enumerated twice.");
            }

            _enumerated = true;

            return ((IEnumerable<T>)items).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    /// <summary>
    /// A non-generic sequence that throws when it is enumerated a second time.
    /// </summary>
    private sealed class NonGenericEnumerableOnce(params object?[] items) : IEnumerable
    {
        private bool _enumerated;

        public IEnumerator GetEnumerator()
        {
            if (_enumerated)
            {
                throw new InvalidOperationException("The sequence was enumerated twice.");
            }

            _enumerated = true;

            return items.GetEnumerator();
        }
    }
}
