using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Immutable;

namespace YANLib.Tests.Library;

public partial class YANObjectTest
{
    #region ChangeTimeZoneAllProperty collections and depth

    [Fact]
    public void ChangeTimeZoneAllProperty_DictionaryValuesOfReferenceType_AreWalkedInPlace_Object()
    {
        // Arrange
        var shared = new TzEvent { At = Hour(1) };
        var input = new TzEventDictionaryHolder
        {
            Events = new Dictionary<string, TzEvent> { ["a"] = shared, ["b"] = new TzEvent { At = Hour(2) }, ["c"] = shared },
            Sorted = new SortedDictionary<int, TzEvent> { [1] = new TzEvent { At = Hour(3) } },
            Lists = new Dictionary<string, List<DateTime>> { ["d"] = [Hour(4)] },
            Table = new Hashtable { ["e"] = new TzEvent { At = Hour(5) } }
        };

        input.ReadOnlyEvents["f"] = new TzEvent { At = Hour(6) };

        var events = input.Events;

        // Act
        _ = input.ChangeTimeZoneAllProperty(0, 7);

        // Assert (8.x left dictionary values that are not DateTime unchanged; a shared value is converted once)
        Assert.Same(events, input.Events);
        Assert.Equal(Hour(8), shared.At);
        Assert.Equal(Hour(9), input.Events["b"].At);
        Assert.Equal(Hour(10), input.Sorted[1].At);
        Assert.Equal(Hour(11), input.Lists["d"][0]);
        Assert.Equal(Hour(12), ((TzEvent)input.Table["e"]!).At);
        Assert.Equal(Hour(13), input.ReadOnlyEvents["f"].At);
    }

    [Fact]
    public void ChangeTimeZoneAllProperty_ReferenceElementsOfOtherCollections_AreWalkedInPlace_Object()
    {
        // Arrange
        var input = new TzEventCollectionHolder
        {
            Set = [new TzEvent { At = Hour(1) }],
            Queue = new Queue<TzEvent>([new TzEvent { At = Hour(2) }]),
            Linked = new LinkedList<TzEvent>([new TzEvent { At = Hour(3) }]),
            Immutable = [new TzEvent { At = Hour(4) }],
            Bag = [new TzEvent { At = Hour(5) }]
        };

        // Act
        _ = input.ChangeTimeZoneAllProperty(0, 7);

        // Assert (8.x left the elements of a set, a queue and other collections that are not lists unchanged)
        Assert.Equal(Hour(8), input.Set.Single().At);
        Assert.Equal(Hour(9), input.Queue.Peek().At);
        Assert.Equal(Hour(10), input.Linked.First!.Value.At);
        Assert.Equal(Hour(11), input.Immutable.Single().At);
        Assert.Equal(Hour(12), input.Bag.Single().At);
    }

    [Fact]
    public void ChangeTimeZoneAllProperty_StructValuesOfADictionaryOrSet_AreLeftUnchanged_Object()
    {
        // Arrange
        var input = new TzStructCollectionHolder
        {
            Points = new Dictionary<string, TzStruct> { ["a"] = new TzStruct { At = Hour(1) } },
            Boxed = new Dictionary<string, object> { ["b"] = new TzStruct { At = Hour(2) }, ["c"] = new TzEvent { At = Hour(3) } },
            Set = [new TzStruct { At = Hour(4) }]
        };

        // Act
        _ = input.ChangeTimeZoneAllProperty(0, 7);

        // Assert (a struct value cannot be changed in place and the collection is not written back, so it is left alone)
        Assert.Equal(Hour(1), input.Points["a"].At);
        Assert.Equal(Hour(2), ((TzStruct)input.Boxed["b"]).At);
        Assert.Equal(Hour(10), ((TzEvent)input.Boxed["c"]).At);
        Assert.Equal(Hour(4), input.Set.Single().At);
    }

    [Fact]
    public void ChangeTimeZoneAllProperty_ChangedCollectionThatIsNotAList_GoesThroughTheSetter_Object()
    {
        // Arrange
        var input = new TzSetterCountingHolder();

        input.Events = [new TzEvent { At = Hour(1) }];

        var sets = input.EventsSets;

        // Act
        _ = input.ChangeTimeZoneAllProperty(0, 7);

        // Assert (as for a list: the property holding a collection in which something was converted is set again, with the same collection)
        Assert.Equal(sets + 1, input.EventsSets);
        Assert.Equal(Hour(8), input.Events.Single().At);
    }

    [Fact]
    public void ChangeTimeZoneAllProperty_CustomDictionaryType_WalksValuesThenItsOwnProperties_Object()
    {
        // Arrange
        var input = new TzEventDictionary { Created = Hour(1) };

        input["a"] = new TzEvent { At = Hour(2) };

        // Act
        _ = input.ChangeTimeZoneAllProperty(0, 7);

        // Assert
        Assert.Equal(Hour(8), input.Created);
        Assert.Equal(Hour(9), input["a"].At);
    }

    [Fact]
    public void ChangeTimeZoneAllProperty_NeverEndingGraph_ThrowsInvalidOperationException_Object()
    {
        // Arrange
        var input = new TzEndless { At = Hour(1) };

        // Act (8.x walked until memory ran out; 8.3.3 overflowed the stack)
        var exception = Assert.Throws<InvalidOperationException>(() => input.ChangeTimeZoneAllProperty(0, 7));

        // Assert
        Assert.Contains("1000000 levels", exception.Message);
        Assert.Contains(nameof(TzEndless), exception.Message);
    }

    #endregion

    private sealed class TzEvent
    {
        public DateTime At { get; set; }
    }

    private sealed class TzEventDictionaryHolder
    {
        public Dictionary<string, TzEvent> Events { get; set; } = [];

        public SortedDictionary<int, TzEvent> Sorted { get; set; } = [];

        public Dictionary<string, List<DateTime>> Lists { get; set; } = [];

        public Hashtable Table { get; set; } = [];

        public Dictionary<string, TzEvent> ReadOnlyEvents { get; } = [];
    }

    private sealed class TzEventCollectionHolder
    {
        public HashSet<TzEvent> Set { get; set; } = [];

        public Queue<TzEvent> Queue { get; set; } = new();

        public LinkedList<TzEvent> Linked { get; set; } = new();

        public ImmutableHashSet<TzEvent> Immutable { get; set; } = [];

        public ConcurrentBag<TzEvent> Bag { get; set; } = [];
    }

    private sealed class TzStructCollectionHolder
    {
        public Dictionary<string, TzStruct> Points { get; set; } = [];

        public Dictionary<string, object> Boxed { get; set; } = [];

        public HashSet<TzStruct> Set { get; set; } = [];
    }

    private sealed class TzSetterCountingHolder
    {
        private HashSet<TzEvent> _events = [];

        public int EventsSets { get; private set; }

        public HashSet<TzEvent> Events
        {
            get => _events;
            set
            {
                _events = value;
                EventsSets++;
            }
        }
    }

    private sealed class TzEventDictionary : Dictionary<string, TzEvent>
    {
        public DateTime Created { get; set; }
    }

    private sealed class TzEndless
    {
        public DateTime At { get; set; }

        public TzEndless Next
        {
            get => new() { At = At };
            set
            {
            }
        }
    }
}
