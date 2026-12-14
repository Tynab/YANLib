using System.Collections;
using System.Collections.Concurrent;

namespace YANLib.Tests.Library;

public partial class YANObjectTest
{
    #region SinglePass

    // 8.x checked emptiness with Any() and then enumerated the collection again, so these sources threw on the second enumeration and a
    // BlockingCollection<T>.GetConsumingEnumerable() source lost its first item to the check.

    [Fact]
    public void NullAndDefaultChecks_SinglePassSource_EnumerateItOnce_ObjectCollection()
    {
        // Act and Assert
        Assert.True(Once<object?>(null, null).AllNull());
        Assert.True(Once<object?>(1, null).AnyNull());
        Assert.True(Once<object?>(1, 2).AllNotNull());
        Assert.True(Once<object?>(null, 2).AnyNotNull());
        Assert.True(Once(0, 0).AllDefault());
        Assert.True(Once(1, 0).AnyDefault());
        Assert.True(Once(1, 2).AllNotDefault());
        Assert.True(Once(0, 2).AnyNotDefault());
        Assert.True(Once<TestClass?>(null, new TestClass()).AllNullDefault());
        Assert.True(Once<TestClass?>(new TestClass { IntProperty = 1 }, null).AnyNullDefault());
        Assert.True(Once<TestClass?>(new TestClass { IntProperty = 1 }).AllNotNullDefault());
        Assert.True(Once<TestClass?>(null, new TestClass { IntProperty = 1 }).AnyNotNullDefault());
    }

    [Fact]
    public void NullAndDefaultChecks_EmptySinglePassSource_ReturnFalse_ObjectCollection()
    {
        // Act and Assert (an empty collection is still false for every check)
        Assert.False(Once<object?>().AllNull());
        Assert.False(Once<object?>().AnyNull());
        Assert.False(Once<object?>().AllNotNull());
        Assert.False(Once<object?>().AnyNotNull());
        Assert.False(Once<int>().AllDefault());
        Assert.False(Once<int>().AllNotDefault());
        Assert.False(Once<TestClass?>().AllNullDefault());
        Assert.False(Once<TestClass?>().AllNotNullDefault());
        Assert.False(Once<TestClass?>().AllPropertiesDefaults());
        Assert.False(Once<TestClass?>().AllPropertiesNotDefaults());
        Assert.False(Once<string?>().AllValidFields<TestClass>());
        Assert.False(Once<string?>().AllNotValidFields<TestClass>());
    }

    [Fact]
    public void AllNotNull_ConsumingEnumerable_SeesTheFirstItem_ObjectCollection()
    {
        // Arrange
        using var queue = new BlockingCollection<object?> { null, 1 };

        queue.CompleteAdding();

        // Act
        var result = queue.GetConsumingEnumerable().AllNotNull();

        // Assert (8.x consumed the null with Any() and then saw only 1; the check now stops at the null, leaving 1 in the queue)
        Assert.False(result);
        Assert.Equal(1, Assert.Single(queue));
    }

    [Fact]
    public void PropertyChecks_SinglePassSource_EnumerateItOnce_ObjectProperty()
    {
        // Arrange
        var empty = new TestClass();
        var filled = new TestClass { DateProperty = DateTime.UnixEpoch, StringProperty = "s", IntProperty = 1, Value = "v" };

        // Act and Assert
        Assert.True(Once<TestClass?>(empty, empty).AllPropertiesDefaults());
        Assert.True(Once<TestClass?>(filled, filled).AllPropertiesNotDefaults());
        Assert.True(Once<TestClass?>(filled, empty).AnyPropertiesDefaults());
        Assert.True(Once<TestClass?>(empty, filled).AnyPropertiesNotDefaults());
        Assert.True(Once<string?>("IntProperty", "value desc").AllValidFields<TestClass>());
        Assert.True(Once<string?>("Bogus", "IntProperty").AnyValidField<TestClass>());
        Assert.True(Once<string?>("Bogus", null).AllNotValidFields<TestClass>());
        Assert.True(Once<string?>("IntProperty", "Bogus").AnyNotValidField<TestClass>());
    }

    [Fact]
    public void PropertyChecks_SinglePassNames_EnumerateThemOnce_ObjectProperty()
    {
        // Arrange
        var empty = new TestClass();
        var partly = new TestClass { IntProperty = 1 };

        // Act and Assert (the names are read once, even when they are matched against the properties of several objects)
        Assert.True(empty.AllPropertiesDefault(Once<string?>("IntProperty", "StringProperty")));
        Assert.True(partly.AllPropertiesNotDefault(Once<string?>("IntProperty")));
        Assert.True(partly.AnyPropertiesDefault(Once<string?>("IntProperty", "StringProperty")));
        Assert.True(partly.AnyPropertiesNotDefault(Once<string?>("IntProperty", "StringProperty")));
        Assert.True(Once<TestClass?>(empty, empty).AllPropertiesDefaults(Once<string?>("IntProperty", "StringProperty")));
        Assert.True(Once<TestClass?>(partly, partly).AllPropertiesNotDefaults(Once<string?>("IntProperty")));
        Assert.True(Once<TestClass?>(partly, empty).AnyPropertiesDefaults(Once<string?>("IntProperty")));
        Assert.True(Once<TestClass?>(empty, partly).AnyPropertiesNotDefaults(Once<string?>("IntProperty")));
        Assert.False(empty.AllPropertiesDefault(Once<string?>()));
        Assert.False(Once<TestClass?>(empty).AllPropertiesDefaults(Once<string?>()));
    }

    [Fact]
    public void PropertyChecks_NamesInASetWithItsOwnComparer_UseThatComparer_ObjectProperty()
    {
        // Arrange (a collection of names is not copied, so its own Contains still decides, as with Enumerable.Contains before)
        var partly = new TestClass { IntProperty = 1 };
        var names = new HashSet<string?>(StringComparer.OrdinalIgnoreCase) { "intproperty" };

        // Act and Assert
        Assert.True(partly.AllPropertiesNotDefault(names));
        Assert.True(Once<TestClass?>(partly).AllPropertiesNotDefaults(names));
    }

    [Fact]
    public void ChangeTimeZoneAllProperties_SinglePassSource_EnumeratesItOnce_ObjectCollection()
    {
        // Arrange
        var first = new TestClass { DateProperty = new DateTime(2024, 1, 1, 10, 0, 0) };
        var second = new TestClass { DateProperty = new DateTime(2024, 1, 1, 11, 0, 0) };

        // Act
        var result = Once<TestClass?>(first, second).ChangeTimeZoneAllProperties(0, 7);

        // Assert
        Assert.Equal([first, second], result!);
        Assert.Equal(new DateTime(2024, 1, 1, 17, 0, 0), first.DateProperty);
        Assert.Equal(new DateTime(2024, 1, 1, 18, 0, 0), second.DateProperty);
    }

    #endregion

    private static ObjectEnumerableOnce<T> Once<T>(params T[] items) => new(items);

    /// <summary>
    /// A sequence that throws when it is enumerated a second time.
    /// </summary>
    private sealed class ObjectEnumerableOnce<T>(T[] items) : IEnumerable<T>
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
}
