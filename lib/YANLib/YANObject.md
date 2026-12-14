### YANObject - Object Utility Library


## Overview

`YANObject` is a comprehensive utility library that provides extension methods for object operations and validations in C# applications. It offers a wide range of methods for checking null values, default values, property states, and manipulating objects and collections.


## Features

The library is organized into several functional categories:

### Basic Object Operations

- **Null Checking**: `IsNull` / `IsNotNull` were removed in 8.3.3 by mistake and are restored as obsolete shims in 8.4.0; use `is null` / `is not null`
- **Default Value Checking**: Check if values match their type's default value
- **Null/Default Combined Checking**: Verify if objects are null or have default property values
- **Collection Emptiness**: Check if collections are null or empty

### Collection Operations

- **Null Checking**: Methods to check if all or any elements in a collection are null
- **Default Value Checking**: Determine if all or any elements have default values
- **Combined Checks**: Methods that combine null and default value checks for collections

### Property Operations

- **Property Default Checking**: Check if all or any properties of an object have default values
- **Property Selection**: Perform checks on specific named properties
- **Collection Property Checks**: Apply property checks across collections of objects

### Object Manipulation

- **Time Zone Conversion**: Change time zones for all DateTime properties in objects or collections
- **Object Copying**: Create shallow copies of objects (getter-only collections included); a runtime type that cannot be constructed is rejected


## Usage Examples

### Basic Object Operations

```csharp
// Null checking
object? obj = null;
bool isNull = obj is null;          // Returns true
bool isNotNull = obj is not null;   // Returns false
// IsNull()/IsNotNull() were removed in 8.3.3 by mistake and are restored as obsolete shims in 8.4.0; use `is null` / `is not null`

// Default value checking
int value = 0;
bool isDefault = value.IsDefault();      // Returns true
bool isNotDefault = value.IsNotDefault(); // Returns false

// Combined null/default checking
TestClass? testObj = new TestClass();
bool isNullDefault = testObj.IsNullDefault();      // Returns true if null or all properties are default
bool isNotNullDefault = testObj.IsNotNullDefault(); // Returns true if not null and has non-default properties

// Collection emptiness
IEnumerable<int>? collection = new List<int>();
bool isNullEmpty = collection.IsNullEmpty();      // Returns true if null or empty
bool isNotNullEmpty = collection.IsNotNullEmpty(); // Returns true if not null and not empty
```

### Collection Operations

```csharp
// Check if all elements are null
IEnumerable<object?> collection = new object?[] { null, null, null };
bool allNull = collection.AllNull(); // Returns true

// Check if any element is null
IEnumerable<object?> mixedCollection = new object?[] { new object(), null, new object() };
bool anyNull = mixedCollection.AnyNull(); // Returns true

// Check if all elements are not null
IEnumerable<object?> nonNullCollection = new object?[] { new object(), new object(), new object() };
bool allNotNull = nonNullCollection.AllNotNull(); // Returns true

// Check if all elements have default values
IEnumerable<int> defaultCollection = new int[] { 0, 0, 0 };
bool allDefault = defaultCollection.AllDefault(); // Returns true

// Check if any element has a non-default value
IEnumerable<int> mixedDefaultCollection = new int[] { 0, 1, 0 };
bool anyNotDefault = mixedDefaultCollection.AnyNotDefault(); // Returns true
```

### Property Operations

```csharp
// Check if all properties have default values
var obj = new TestClass();
bool allPropsDefault = obj.AllPropertiesDefault(); // Returns true if all properties have default values

// Check if any property has a non-default value
var objWithValue = new TestClass { StringProperty = "test" };
bool anyPropNotDefault = objWithValue.AnyPropertiesNotDefault(); // Returns true

// Check specific properties
var objWithMixedValues = new TestClass { StringProperty = "test", IntProperty = 0 };
bool specificPropDefault = objWithMixedValues.AllPropertiesDefault(["IntProperty"]); // Returns true

// Check properties across a collection
IEnumerable<TestClass?> objCollection = new TestClass?[] 
{
    new TestClass { StringProperty = "test1" },
    new TestClass { StringProperty = "test2" }
};

bool allCollectionPropsNotDefault = objCollection.AllPropertiesNotDefaults(["StringProperty"]); // Returns true
```

### Object Manipulation

```csharp
// Change time zone for DateTime properties
var dateObj = new TestClass
{
    DateProperty = new DateTime(2023, 1, 1, 12, 0, 0, DateTimeKind.Utc),
    StringProperty = "test"
};

var convertedObj = dateObj.ChangeTimeZoneAllProperty(0, 7); // Convert from UTC to UTC+7

// Create a shallow copy of an object
var original = new TestClass
{
    DateProperty = new DateTime(2023, 1, 1),
    StringProperty = "test",
    IntProperty = 42
};

var copy = original.Copy(); // Creates a new instance with the same property values
```


## Property Rules

- **Which properties**: the property checks (`IsNullDefault`, `AllPropertiesDefault`, `AnyPropertiesNotDefault`, ...) use the public instance properties of the object's runtime type, inherited ones included. Indexers, write-only properties and by-ref-like (`Span<T>`) properties are skipped, and for a property hidden with `new` only the most-derived one is used.
- **Default values**: reference types (strings included) are default when `null`; value types are compared with `default(T)` (a struct's explicit parameterless constructor is not run).
- **Getters**: the getters are called one property at a time until the result is known, so the getters after the deciding property are not called (`new User { Name = "x" }.IsNullDefault()` can stop at `Name`). An exception thrown by a getter that is called propagates, wrapped in a `TargetInvocationException` whose `InnerException` is that exception (on every call, whether the property is read through reflection or through its compiled accessor, see Performance Considerations), so whether a throwing getter surfaces depends on the property values and order.
- **Names**: the `names` overloads match property names case-sensitively. When none of the names matches a property, `AllPropertiesDefault`, `AllPropertiesNotDefault` and their collection versions return `false`.
- **Collections**: `AllPropertiesDefaults` / `AllPropertiesNotDefaults` return `false` when the collection contains a `null` element.
- **Single pass**: every collection check (`AllNull`, `AnyDefault`, `AllNullDefault`, `AllPropertiesDefaults`, `AllValidFields`, ...) enumerates its collection at most once and stops as soon as the answer is known, so a single-pass source (a generator, `BlockingCollection<T>.GetConsumingEnumerable()`) is checked whole, its first item included, and a generator runs once. A `names` sequence is read once too: a `names` argument that is an `ICollection<string>` (an array, a `List<string>`, a `HashSet<string>` with its own comparer) is used as is, any other sequence is copied into an array first. `null` and empty collections keep their results (`false`).
- **Field names**: `IsValidField<T>` checks the first space-separated token of the string against the readable, non-indexer public instance properties of `T` (inherited ones included), case-insensitively with an exact match preferred, the same lookup as `YANExpression.PropertyExpression`. A `null`, empty or whitespace string is never a valid field, so `IsNotValidField<T>` is always the opposite of `IsValidField<T>`, `AllValidFields` is `!AnyNotValidField` and `AnyValidField` is `!AllNotValidFields` for a non-empty sequence.


## Time Zone Conversion Rules

`ChangeTimeZoneAllProperty` (and `ChangeTimeZoneAllProperties` for each element) changes the object graph in place:

- Every object (class instance) is converted at most once, so parent/child back-references and shared references are safe. Items reached through `ArraySegment<T>` values are the exception: an array reachable both directly and through a segment over it, or through overlapping segments, has its `DateTime` items, boxed `DateTime` items and struct items converted once per path (class items are still converted once).
- Readable and writable public instance properties are walked, inherited ones included and indexers excluded; a base property hidden with `new` by a property of another type is walked too (as in 8.3.3). `DateTime` and `DateTime?` values are converted and written back. Any other value that is walked (an object or a struct) is written back with the property's setter when a `DateTime` was converted somewhere inside it, once everything reachable from it has been walked and before the next property is read, as in 8.3.3. So a property whose getter returns a copy (a defensive copy such as `get => _dates.ToList()`, a computed wrapper, a JSON-backed object) receives the converted copy, and a later property that this setter writes (a DTO or wrapper over the owner's own `DateTime` properties) is read, and converted, after the setter has run. State that is reachable through two paths is converted once per path. As in 8.3.3, a copy getter over an object or field that is also reachable through a second copy getter, or a wrapper `Period { get => new() { Start = Start, End = End }; set { Start = value.Start; End = value.End; } }` declared next to the `Start` and `End` it copies, shifts that state twice. A copy getter over an object or field that is also reachable through a writable property, such as `List<DateTime> Copy { get => Direct.ToList(); set => Direct = value; }` next to `List<DateTime> Direct { get; set; }`, shifts it twice too (8.3.3 threw `TargetParameterCountException` for a `Dictionary<TKey, DateTime>`), when the writable property comes first in property order (see the work-list rule below), the copy's setter stores a copy (`set => Direct = value.ToList()`) or the copy is a struct; with the copy property first and `set => Direct = value`, a copied list, array, dictionary or other class instance is shifted once (8.3.3 threw for the dictionary): the setter stores the converted copy, and the writable property then returns that object, which is not converted again (see Changes since 8.3.3). Three cases that shift twice are new (see Changes since 8.3.3). A field exposed both by a getter-only list, array or dictionary property (walked by the getter-only rule below) and by a writable copy getter, such as `List<DateTime> View => _d;` next to `List<DateTime> Copy { get => _d.ToList(); set => _d = value; }`, is shifted twice, where 8.3.3 shifted this list once (for a `Dictionary<TKey, DateTime>` field 8.3.3 threw `TargetParameterCountException`), when the getter-only property comes first in property order or the copy's setter stores a copy (`set => _d = value.ToList()`); with the copy property first and `set => _d = value`, it is shifted once (8.3.3 threw `TargetParameterCountException` for a `Dictionary<TKey, DateTime>` field). A dictionary or `IList<DateTime?>` type whose own writable property holds the collection behind its interface (`IList<DateTime?>` implemented over `public List<DateTime?> Backing { get; set; }`) has those values converted through the interface and again through that property, and such a writable type with a writable property that returns a copy of its values (a serializer surrogate such as `List<Entry> Entries { get => ...; set => ...; }` or a snapshot such as `List<DateTime> Days { get => _d.Values.ToList(); set => ...; }`) has them converted through the interface and again through that copy. No other setter is called: not for strings, numbers or other values that are not walked, not for a value in which nothing was converted, and not for a second reference to an object already converted. (A struct item of a read-only list, such as `ReadOnlyCollection<MyStruct>`, is converted in a copy that is then discarded, but it still counts as converted, so the setter of a property holding that list is called with the unchanged list.) Along the path to a converted `DateTime`, ordinary properties are therefore set again with the object they already hold.
- A getter-only property is walked only when its declared type is an array, list or dictionary type, either a class (`DateTime[]`, `List<T>`, `Dictionary<TKey, TValue>`, a class deriving from them) or an interface (`IList<T>`, `IDictionary<TKey, TValue>`, `IList`, `IDictionary`), and its value is not a struct; the collection is converted in place. A getter-only struct value (`ArraySegment<T>`, `ImmutableArray<T>`, ..., even behind an `IList<T>` property) and a getter-only property declared as another interface (`IReadOnlyList<T>`, `ICollection<T>`, `IEnumerable<T>`, ...) are not walked.
- Lists and arrays of `DateTime` / `DateTime?`, and dictionaries with `DateTime` / `DateTime?` values (`IDictionary<TKey, DateTime>`), are converted when they are writable. Read-only ones (`ReadOnlyCollection<T>`, `ImmutableArray<T>`, `ReadOnlyDictionary<TKey, TValue>`, ...) are left unchanged. The elements of other lists (`IList`, e.g. `List<Order>`, `object[]`) are walked, and an element in which a `DateTime` was converted is written back into a writable list (`list[i] = element`, which raises a `Replace` event on an `ObservableCollection<T>`), as in 8.3.3. A type that implements `IDictionary<TKey, DateTime>` / `IDictionary<TKey, DateTime?>`, or `IList<DateTime?>` without the non-generic `IList` (an explicit interface implementation, a `ReadOnlyDictionary<TKey, DateTime>` subclass, ...), has its values or items converted as above and then its own readable and writable properties walked, as 8.3.3 did for such a type without a public settable indexer (for a `Dictionary<TKey, DateTime>` subclass 8.3.3 threw `TargetParameterCountException`); its getter-only properties are not walked, not even a getter-only list or dictionary, since they can be views of the values just converted. A type that implements `IList<DateTime>` without `IList` has only its items converted, as in 8.3.3.
- An `ArraySegment<T>` is handled like an array holding only the segment's items: they are converted or walked in the underlying array (a struct item is written back into it), and the items outside the segment are left alone.
- The values of other dictionaries (`Dictionary<string, Order>`, `SortedDictionary<int, Order>`, `Hashtable`, ...) and the elements of other collections that are not lists, that is any type implementing `ICollection<T>` or `ICollection` (`HashSet<Order>`, `Queue<Order>`, `Stack<Order>`, `LinkedList<Order>`, `ConcurrentBag<Order>`, `ImmutableHashSet<Order>`, ...), are walked in place when they are class instances (a list or an array value included, such as the `List<DateTime>` values of a `Dictionary<string, List<DateTime>>`): they are read once into a snapshot and walked in order, and then the collection's own properties are walked (for a custom dictionary type, `class Schedule : Dictionary<string, Order> { public DateTime Created { get; set; } }`). Nothing is written back into the collection itself (no indexer, `Add` or rebuild), so values or elements that are structs, `DateTime` items of a `HashSet<DateTime>` and dictionary keys are left unchanged. When something was converted inside such an element, the property holding the collection is set again with the same collection, as for a list. An element whose hash code or sort order depends on a `DateTime` that is converted (a record with a `DateTime` in a `HashSet<T>`, an element of a `SortedSet<T>` ordered by date) stays where the collection put it before the change, so lookups in that collection can then miss it; rebuild such a collection after the call. Multi-dimensional arrays are left unchanged.
- Strings, primitives, enums, date/time/number types and non-data types (`Type` and other reflection objects, delegates, streams, text readers and writers (`TextReader`, `TextWriter`: `StringWriter`, `StreamReader`, ...), tasks, threads, wait handles, cancellation tokens and their sources, safe handles, pointers) are not walked into. Neither is a class deriving from one of these types, so the `DateTime` properties it declares itself (`class LogWriter : StringWriter { public DateTime Started { get; set; } }`, `class Job : CancellationTokenSource`, `class Work : Task`) are left unchanged, as the input, as a property value or as a list item (see Changes since 8.3.3). A `Lazy<T>` value is not walked and the walk never reads its `Value` (as in 8.3.3), so a `Lazy<T>` property does not run its factory; a class deriving from `Lazy<T>` has its own properties walked. A getter-only list property whose own getter reads a lazy value (`public List<DateTime> Dates => _lazy.Value;`) is still called by the walk (getter-only rule above), so that lazy factory runs during the walk (8.3.3 did not call getter-only properties).
- A property whose getter throws is skipped; an exception thrown by a setter propagates.
- Objects and structs are walked from a work list, not recursively, so the depth of the graph (a long linked list, a deep tree, a chain of structs) is not limited by the call stack. The order is that of 8.3.3: depth first, in property / item order (properties in the order `Type.GetProperties` returns them, which on .NET 8 is a class's own properties in declaration order, then the inherited ones, so a property declared in a derived class comes before one declared in its base class); a value found in a property or an item is walked, and written back (rules above), before the next property or item of its owner is read. The getter calls on a list differ slightly: each item of a list of objects (`IList`) is read once (8.3.3 read each non-null item twice, to test it for `null` and to walk it), and the walk also reads the list's `IsReadOnly` before its items and its `Count` once more than 8.3.3 did (before the items of an `IList`, after those of an `IList<DateTime>`). This is visible only through a custom list whose getters have side effects; the converted values are the same. The work list holds one entry per level of the path being walked, not one per list item. A path deeper than 1 000 000 levels from the input throws `InvalidOperationException`: each object is walked once and has finitely many properties, so only a graph that never ends, such as a getter that returns a new object on every call whose type leads back to itself, or a getter-only list property that builds new objects of that kind on every call, can grow that deep (8.3.3 overflowed the stack at about 3 000 levels on a 1 MB thread and 30 000 on the main thread). The values converted before the exception stay converted, and the pending write-backs of the path are not made.
- The walk calls every public getter that the rules above read, on every object it reaches, so it runs any code those getters run. An ORM entity with lazy loading (Entity Framework Core proxies, NHibernate) loads its related data, one query per navigation property not yet loaded, and the walk then converts the loaded entities too; a detached or disposed context can make those getters throw (the property is then skipped). Load what should be converted first (`Include`), or pass DTOs or entities from a context without lazy loading.


## Copy Rules

- For a class, `Copy()` creates an instance of the input's runtime type (`Base b = new Derived(); b.Copy()` is a `Derived`). When the runtime type differs from `T` and has no public parameterless constructor, so that no copy of it can be created, `Copy()` throws `NotSupportedException` before any constructor runs: `object s = "abc"; s.Copy()`, a `Uri` typed as `object`, or a derived type without such a constructor typed as its base (8.x returned a bare `new T()`, losing the value or the derived type's properties). The readable and writable public instance properties of that type, inherited ones included and indexers excluded, are copied; a base property hidden with `new` by a property of another type is copied too (as in 8.3.3). Reference values are shared (shallow copy).
- Only properties are copied, so a collection type is rejected, since a copy of its properties would lose its items (or share the property that holds them): when the input's runtime type is a class that implements `IList` (arrays included), `IDictionary`, `ICollection` or `ICollection<T>` (`List<T>`, `Dictionary<TKey, TValue>`, `HashSet<T>`, `LinkedList<T>`, `ObservableCollection<T>`, `Queue<T>`, `Stack<T>`, `ConcurrentQueue<T>`, `ConcurrentStack<T>`, `ConcurrentBag<T>`, `BlockingCollection<T>`, the non-generic `Queue` and `Stack`, `NameValueCollection`, a class deriving from `List<T>`, an `int[]`, a `ReadOnlyCollection<T>` or a `BitArray` typed as `object`, ...), `Copy()` throws `NotSupportedException`, before any constructor runs. Use the collection's own copy constructor (`new List<T>(list)`, `new Dictionary<TKey, TValue>(dictionary)`, `new Queue<T>(queue)`) or `ToList`, `ToArray`, `ToDictionary` instead. `null` is still returned as `null`, a struct collection (`ArraySegment<T>`, `ImmutableArray<T>`) is copied by value like any struct (the copy shares its items, as an assignment does), and `string` is not treated as a collection type (a `string` typed as `object` is rejected for having no public parameterless constructor, see above). A class that implements none of these interfaces is copied as before, its properties only: a class that implements only `IEnumerable`, `IEnumerable<T>` or `IReadOnlyCollection<T>` is not rejected, so the items that it stores are not copied (`new StringDictionary { { "a", "1" } }.Copy()` returns an empty `StringDictionary`), and neither are those of `PriorityQueue<TElement, TPriority>`, which implements no collection interface (the copy is empty).
- When the copy is an instance of the runtime type, its public parameterless constructor runs; an exception thrown by it surfaces as `TargetInvocationException`.
- A getter-only collection property (`public List<int> Items { get; } = new();`) is copied by adding the input's items to the copy's own collection, shallowly like the other properties, after the settable properties: when the property is declared as a class or interface that is or implements `ICollection<T>` (`List<T>`, `HashSet<T>`, `Dictionary<TKey, TValue>`, `ICollection<T>`, `IList<T>`, ...), the new instance's getter returns a non-null collection that is not read-only and is not the input's own instance, and the input's getter returns a non-null sequence of the same element type. The items are added after any that the copy's constructor put there (a constructor that seeds `Items = [1]` gives `[1, 1, ...]`). An array (read-only as an `ICollection<T>`), a read-only collection and a getter that returns the same instance for both objects are left as they are, and the getters of other getter-only properties are not called.
- The properties are copied one at a time, each getter followed by its setter; an exception thrown by a getter or a setter surfaces as a `TargetInvocationException` whose `InnerException` is that exception, and the later properties are not copied.
- For a value type, `Copy()` returns the value itself (assigning a struct already copies all of its fields); a boxed struct passed as `object` is returned in a new box, except that a boxed primitive (`bool`, `char`, `byte`, `sbyte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong`, `nint`, `nuint`, `float`, `double`) or a boxed enum is returned as the same box.


## Changes in 9.0.0

- Single pass: the collection checks (`AllNull`, `AnyNull`, `AllNotNull`, `AnyNotNull`, `AllDefault`, ..., `AllNullDefault`, ..., `AllPropertiesDefaults`, ..., `AllValidFields`, `AnyValidField`, `AllNotValidFields`, `AnyNotValidField`) and the `names` overloads enumerate each sequence at most once. 8.x ran `Any()` first and then enumerated again, so a `BlockingCollection<T>.GetConsumingEnumerable()` source lost its first item to the emptiness check, a generator ran twice, and a `names` generator ran once per property of every object checked. The results for `null`, empty and ordinary collections are unchanged. (For `T = string`, `AllNullDefault` and the other three combined checks call the `YANText` checks.)
- `Copy()` throws `NotSupportedException` when the input's runtime type differs from `T` and has no public parameterless constructor (`object s = "abc"; s.Copy()`, a `Uri` typed as `object`, a derived type without one typed as its base); 8.x returned a bare `new T()` or a base instance without the derived properties.
- `Copy()` copies the items of getter-only collection properties (`public List<int> Items { get; } = new();`) into the copy's own collection (see Copy Rules); 8.x left them as the copy's constructor made them, usually empty.
- `ChangeTimeZoneAllProperty` walks, in place, the class-instance values of any dictionary (`Dictionary<string, Order>`, `Hashtable`, ...) and the class-instance elements of other collections (`HashSet<Order>`, `Queue<Order>`, `LinkedList<Order>`, ...), which 8.x left unchanged (see Time Zone Conversion Rules).
- `ChangeTimeZoneAllProperty` throws `InvalidOperationException` for a path deeper than 1 000 000 levels, a graph that never ends, which 8.4 walked until memory ran out.

## Changes since 8.3.3


- Inherited properties are now checked (8.3.3 and earlier releases ignored them, so this is new rather than a fix of an 8.3.3 regression): `new Derived { BaseName = "x" }.IsNullDefault()` is `false` (was `true`).
- Indexers and write-only properties are skipped: `new List<int>().IsNullDefault()` is `true` (threw `TargetParameterCountException`), a class with a write-only property no longer throws `ArgumentException`.
- Arrays expose the inherited `Rank` and `IsFixedSize`, so every array, even an empty one, is no longer null-default: `Array.Empty<int>().IsNullDefault()` is `false` (was `true`).
- Exception types expose the inherited `Message`: `new InvalidOperationException().IsNullDefault()` is `false` (was `true`).
- Inherited getters are called, so an inherited getter that throws can now surface as a `TargetInvocationException`.
- A struct property is compared with `default(T)`, not with an instance built by its parameterless constructor.
- `AllPropertiesDefault(names)` (and `AllPropertiesDefaults(names)`, `AllPropertiesNotDefaults(names)`) return `false` when no name matches a property (were `true`).
- `AllPropertiesDefaults` / `AllPropertiesNotDefaults` return `false` for a collection that contains `null` (a `null` element satisfied both).
- `ChangeTimeZoneAllProperties` is eager: `people.ChangeTimeZoneAllProperties(0, 7);` with the result ignored converted nothing, and enumerating the lazy result twice (`r.Count(); r.ToList();`) shifted the objects twice (+14 h). It now converts once, in input order, before returning an array, and an object listed twice or shared by several elements is converted once.
- `ChangeTimeZoneAllProperty` no longer throws for classes with a public read-write indexer (`TargetParameterCountException`), `Dictionary<TKey, DateTime>` properties (now converted), read-only lists such as `ReadOnlyCollection<DateTime>` (`NotSupportedException`, now left unchanged), non-empty multi-dimensional arrays such as `DateTime[,]` (`ArgumentException`, now left unchanged) or `Stream` properties (`MemoryStream.ReadTimeout`), and no longer crashes the process with a stack overflow on parent/child back-references.
- `ChangeTimeZoneAllProperty` converts `DateTime?` items of lists and arrays (`List<DateTime?>`, `DateTime?[]`, as properties or as the input itself), which 8.3.3 left unchanged, and `ArraySegment<DateTime?>` items (8.3.3 threw `TargetParameterCountException`).
- `ChangeTimeZoneAllProperty` walks the items inside an `ArraySegment<T>` of other items (`ArraySegment<Order>`, `ArraySegment<object>`, struct items), as a property or as the input itself, and leaves the rest of the underlying array alone (8.3.3 threw `TargetParameterCountException`).
- `ChangeTimeZoneAllProperty` converts an object reached through several references once (it was shifted once per reference). This includes the converted copy that a copy getter stores in the writable property it copies when it comes before that property in property order (see Time Zone Conversion Rules): with `List<DateTime> Copy { get => Direct.ToList(); set => Direct = value; }` declared before `List<DateTime> Direct { get; set; }` in the same class, `(0, 7)` turns 10:00 into 17:00, where 8.3.3 gave 00:00 the next day (see the rules above). It also converts getter-only lists, arrays and dictionaries and `DateTime` items of `object` lists, and skips throwing getters. It calls fewer setters: 8.3.3 set every readable and writable property that held a non-null value (strings, numbers, objects with nothing to convert, a second reference to a shared object) and every non-null item of a list (a read-only one such as a non-empty `ReadOnlyCollection<Order>` threw `NotSupportedException`; its items are now converted in place), so a setter that rejects every write (for example on a read-only `CultureInfo` property) failed the walk with `TargetInvocationException` and every item of an `ObservableCollection<T>` raised a `Replace` event. Now a property or a writable-list item is set only when it holds a `DateTime` or a value in which a `DateTime` was converted (see the rules above), still after that value has been walked; a property whose getter returns a copy still receives the converted copy.
- `ChangeTimeZoneAllProperty` and `ChangeTimeZoneAllProperties` no longer recurse into class instances or structs, so deep graphs are converted at any depth (measured with Release builds: with a node class holding a `DateTime` and a `Next` property, 8.3.3 crashed the process with a stack overflow on a 3 000-node linked list on a thread with a 1 MB stack and on a 30 000-node one on the main thread with an 8 MB stack; with a struct holding a `DateTime` and an `object`- or interface-typed `Next` property, it crashed at about 2 150 levels on a 1 MB stack and about 17 400 on the 8 MB main thread; a 1 000 000-node list and a 1 000 000-level struct chain are now converted on both). Properties and items are still read, converted and written back in 8.3.3's order (a referenced object is walked, and written back, as soon as its property is read); only the getter calls on a list differ: an item of an `IList` is read once instead of twice, and the list's `IsReadOnly` and one more `Count` are read (see the rules above). The walk now keeps every object and struct it walks until it returns (see Performance Considerations). A graph that never ends, such as a writable property whose getter returns a new object on every call whose type leads back to itself, ran until memory ran out in 8.4 instead of crashing the process with a stack overflow, and throws `InvalidOperationException` past 1 000 000 levels since 9.0.0. The same holds for a getter-only list property that builds new objects of that kind on every call (a view over a cyclic model), for which 8.3.3 returned normally because it skipped getter-only properties.
- `ChangeTimeZoneAllProperty` converts the values of a writable type that implements `IDictionary<TKey, DateTime>` / `IDictionary<TKey, DateTime?>` through an explicit interface implementation and the `DateTime?` items of a type that implements only `IList<DateTime?>`, which 8.3.3 left unchanged (it threw `TargetParameterCountException` when the type has a public read-write indexer); as in 8.3.3, the readable and writable properties of these types, and of a `ReadOnlyDictionary<TKey, DateTime>` subclass (whose values stay unchanged), are walked too. When such a type keeps those values in a collection that one of its own writable properties also returns (`IList<DateTime?>` implemented over `public List<DateTime?> Backing { get; set; }`), they are converted twice, once through the interface and once through that property (`(0, 7)` turns 10:00 into 00:00 the next day; 8.3.3 left such `DateTime?` items at 10:00 when the type implements the indexer explicitly, and threw `TargetParameterCountException` when the indexer is public, as for a `Dictionary<TKey, DateTime>` held that way). The same double conversion happens when such a writable type has a writable property whose getter returns a copy of its values (a serializer surrogate such as `List<Entry> Entries { get => ...; set => ...; }` or a snapshot such as `List<DateTime> Days { get => _d.Values.ToList(); set => ...; }`): with `(0, 7)` its values now become 00:00 the next day, where 8.3.3 converted the values of an explicit `IDictionary<TKey, DateTime>` implementer once, through that copy (17:00), converted them once and then threw `TargetParameterCountException` for a `Dictionary<TKey, DateTime>` subclass, and left the items of an `IList<DateTime?>`-only type with a `List<DateTime?>` snapshot at 10:00. A read-only dictionary type with such a copy property is converted once, through the copy, as in 8.3.3.
- `ChangeTimeZoneAllProperty` shifts twice a field exposed both by a getter-only list, array or dictionary property and by a writable property whose getter returns a copy of it, such as a CA2227-style DTO with `public List<DateTime> View => _d;` and `public List<DateTime> Copy { get => _d.ToList(); set => _d = value; }`, when the getter-only property comes first in property order (on .NET 8, a class's own properties come before the ones it inherits, see Time Zone Conversion Rules) or the copy's setter stores a copy (`set => _d = value.ToList()`): the getter-only property is now converted in place, and the copy getter then returns a copy of the converted values, which is converted again and written back. With `(0, 7)`, 10:00 becomes 00:00 the next day (+14 h); 8.3.3 did not read the getter-only property and gave 17:00 (+7 h) for this list, and threw `TargetParameterCountException` for a `Dictionary<TKey, DateTime>` field. With the copy property first and `set => _d = value`, it is shifted once (8.3.3 threw `TargetParameterCountException` for a `Dictionary<TKey, DateTime>` field): the copy is converted first, the setter stores it in the field, and the getter-only property then returns that already-converted list.
- `ChangeTimeZoneAllProperty` leaves unchanged the `DateTime` properties of classes deriving from the non-data framework types it does not walk into (reflection types, delegates, `Stream`, `TextReader` / `TextWriter`, `Task`, `WaitHandle`, `Thread`, `CancellationTokenSource`, `SafeHandle`), as the input, as a property value or as a list item: `class LogWriter : StringWriter { public DateTime Started { get; set; } }`, `class Job : CancellationTokenSource { public DateTime Due { get; set; } }` and `class Work : Task { public DateTime Due { get; set; } }` keep their values, which 8.3.3 converted.
- `Copy()`: `Base b = new Derived(); b.Copy()` returns a `Derived` copy made with `Derived`'s public parameterless constructor (8.3.3 threw `TargetException` when `Derived` adds a settable property, and otherwise returned a `Base` without running that constructor; an exception thrown by it now surfaces as `TargetInvocationException`). Classes with an indexer are copied (a public read-write indexer threw `TargetParameterCountException`), but only their settable properties. Collection types are rejected with `NotSupportedException` (see Copy Rules): `new List<int> { 1, 2 }.Copy()` and the other types with a public read-write indexer threw `TargetParameterCountException` in 8.3.3, while `new HashSet<int> { 1, 2 }.Copy()`, `LinkedList<T>`, `SortedSet<T>` and other `ICollection<T>` types without a public read-write indexer returned a copy of their settable properties only, so without the items unless a public settable property held them (an `ICollection<T>` over `public List<T> Items { get; set; }`, or an `IList<T>` that implements its indexer explicitly over such a list, returned a copy sharing that list, and now throws too), and an `int[]` or a `ReadOnlyCollection<T>` typed as `object` returned a new `object`. The classes that implement only the non-generic `ICollection` are rejected too: in 8.3.3, `Queue<T>`, `Stack<T>`, `ConcurrentQueue<T>`, `ConcurrentStack<T>`, `ConcurrentBag<T>`, `BlockingCollection<T>` and the non-generic `Queue` and `Stack` returned an empty collection (typed as `object`, a new `object`), and `NameValueCollection`, `WebHeaderCollection` and a `BitArray` typed as `object` threw `TargetParameterCountException`. A struct is copied by value (returned `default(T)`, e.g. `5.Copy()` was `0`, or threw `TargetParameterCountException` for a struct with a public read-write indexer), and a boxed struct passed as `object` is copied (8.3.3 returned a new `object` without the value, or threw `TargetException` or `TargetParameterCountException`, depending on the struct's properties).
- From a property's second read by the property checks (`IsNullDefault`, `AllPropertiesDefault`, ..., in every form), or its second copy by `Copy`, that property is read or copied through a compiled accessor (see Performance Considerations). This does not change the results, the getter and setter calls or the exception type, message, `HResult` and `InnerException` (except after the `Switch.System.Reflection.ForceInterpretedInvoke` switch is cleared at run time once reflection has read it as set, for a struct property type whose static constructor throws; see Performance Considerations), but the `TargetInvocationException` that wraps a getter or setter exception is created in `YANLib.Implementation`: its `Source` is `YANLib.Implementation` (was `System.Private.CoreLib`) and its `TargetSite` is `PropertyReader.GetValue` or `PropertyCopier.Copy` (was a `MethodBaseInvoker` method). The stack trace of the getter's or setter's own exception shows the compiled accessor (`YANObject_Get_<Name>`, `YANObject_Copy_<Name>`) where it showed reflection's invoke stub (`InvokeStub_<Type>.get_<Name>`, `InvokeStub_<Type>.set_<Name>`); the JIT can inline a small getter into that accessor, so the getter's own frame can be missing, and when the JIT turns the setter call into a tail call the accessor's frame is missing. `Assembly.GetCallingAssembly()` called in a getter can return `Anonymously Hosted DynamicMethods Assembly` (was `YANLib.Implementation`): seen for value-type properties, while for a reference-type property the JIT usually tail-calls the getter and it still returns `YANLib.Implementation`; the same holds for a setter called by `Copy` unless that call is a tail call. The first read and the first copy of each property still go through reflection and are unchanged.
- The per-type caches hold their types weakly (`ConditionalWeakTable` instead of `ConcurrentDictionary`): a type of a collectible `AssemblyLoadContext` (a plugin) used with the property checks, `Copy`, `ChangeTimeZoneAllProperty`, `IsValidField` or the other name lookups no longer keeps that context from unloading. 8.3.3 cached the properties read by the property checks per type for the life of the process (its `Copy` and `ChangeTimeZoneAllProperty` cached nothing); every per-type cache now holds its types weakly. Results are unchanged. (Serializing or deserializing a type with `YANJson`, or with `System.Text.Json` directly, through reflection-based metadata is not covered, because System.Text.Json caches the type: with `YANJson`'s default options, `JsonSerializerOptions.Default` or another options instance that stays alive, or one whose settings equal those of a live instance, the context stays loaded; with options of their own settings created for the call and dropped, it unloads only after System.Text.Json later builds metadata through reflection elsewhere in the process; with source-generated metadata in the plugin, it unloads right away. See *Collectible AssemblyLoadContexts (plugins)* on the YANJson page.)
- `IsValidField` no longer throws `AmbiguousMatchException` for a property hidden with `new`, and the indexer `Item` and write-only properties are no longer valid fields.
- Blank field names are never valid again (as in 8.3.2): `["Name", null].AllValidFields<User>()` and `["Name", "  "].AllValidFields<User>()` are `false` (were `true`), `IsNotValidField` of `null` / `""` / whitespace is `true` (was `false`) and `["Name", null].AnyNotValidField<User>()` is `true` (was `false`).


## Performance Considerations

- The library caches, per type, the property list, the `default(T)` value of each property type and, for the property checks (`IsNullDefault`, `IsNotNullDefault`, `AllPropertiesDefault`, `AnyPropertiesNotDefault`, ..., in every form) and `Copy`, an accessor for each property (thread-safe `ConditionalWeakTable`s, which hold the types weakly: a type of a collectible `AssemblyLoadContext`, such as a plugin, does not keep that context from unloading, and its cache entries go with it; other types stay cached for the life of the process). `ChangeTimeZoneAllProperty` keeps its per-type answers (whether a type is walked into, converted as a dictionary or as an `ArraySegment<T>`) the same way. An accessor makes its first call through reflection, as before, and on its second call compiles the property's getter (for `Copy`, its getter and setter) into a `DynamicMethod` that the later calls use, the way .NET 8 reflection itself switches from its first, interpreted call to an emitted stub; so a type that is checked or copied once compiles nothing. A pointer, function pointer or `ref`-returning property is always read through reflection, and so is every property where reflection is told to interpret every call (the `Switch.System.Reflection.ForceInterpretedInvoke` app-context switch) or dynamic code is not compiled. That switch is honoured as it is set when an accessor would compile (its second call), while reflection keeps the value it read first, so one change at run time is not mirrored: when reflection has read the switch as set (from `runtimeconfig.json`, say) and it is cleared later with `AppContext.SetSwitch`, reflection keeps interpreting every call while the accessors compiled after that do not. This matters only for a struct property type whose static constructor throws: reflection throws a `TargetInvocationException` wrapping the `TypeInitializationException` on every read, without running the getter, while an accessor compiled after that runs the getter: the property checks then throw the `TypeInitializationException` unwrapped, and `Copy` copies the property. Apart from that case, the results, the getter and setter calls and their order, and the exception type, message, `HResult` and `InnerException` are the same as with reflection: an exception thrown by a getter, a setter or the runtime type's constructor surfaces as a `TargetInvocationException` whose `InnerException` is that exception. From an accessor's second call on, that `TargetInvocationException` is thrown by `YANLib.Implementation` rather than by the reflection invoker, so its `Source`, its `TargetSite` and the stack traces differ (see Changes since 8.3.3). `ChangeTimeZoneAllProperty` still reads and writes through reflection
- Measured with Release builds (Stopwatch, medians over 6 runs on a shared 4-CPU Linux container, compared with the reflection version), steady state: `IsNullDefault` of a 6-property DTO whose properties are all default (6 getters) 199 → 99 ns; `AllPropertiesNotDefault()` reading 6 properties 190 → 96 ns; `AllPropertiesNotDefault("A", "C", "E")` 407 → 329 ns (the name lookup, which allocates the same 384 bytes, takes most of it); `Copy` of a 10-property DTO 597 → 89 ns, with 328 → 112 bytes allocated (values are no longer boxed). Cold cost of a new type (medians over 15 fresh processes): the first call still goes through reflection and took 0.17 ms instead of 0.16 ms for `IsNullDefault` of a 6-property DTO and 0.89 ms instead of 0.84 ms for `Copy` of a 10-property DTO; the second call, which compiles the getters it reads, took 0.62 ms instead of 0.32 ms and 1.40 ms instead of 0.50 ms (reflection's own second call emits an invoke stub per accessor); the third call took a few microseconds in both versions. The first type of a process costs more, as it also compiles the library code and, on its second call, loads the code-generation infrastructure: its first and second `IsNullDefault` calls took 9.5 and 3.6 ms instead of 8.1 and 2.1 ms, and its first and second `Copy` calls 3.3 and 1.8 ms instead of 2.3 and 0.5 ms
- `ChangeTimeZoneAllProperty` (and `ChangeTimeZoneAllProperties`, for the whole call) keeps every object and struct it walks in a set until it returns, so that each object is converted once, plus one work-list entry per level of the path being walked. Measured with Release builds on a list of 3 000 000 small items holding one `DateTime` each: a peak working set of about 464 MB for class items and 381 MB for struct items (8.3.3, which kept no such set: 307 MB and 188 MB); both completed under a 384 MB GC heap hard limit (`DOTNET_GCHeapHardLimit`)
- `ChangeTimeZoneAllProperties` runs eagerly and sequentially: it enumerates the input once, converts every element in input order before returning, and returns the elements as a new array (enumerating the result again does not convert anything again)
- The thin public facade is marked `DebuggerHidden` and `DebuggerStepThrough`, so the debugger steps from your code straight into the implementation (`YANLib.Implementation`), whose code you can step through


## Implementation Details

- Extension methods are implemented in partial classes for better organization
- Internal implementation methods are separated from the public API
- The library uses nullable reference types for better null safety
- All public methods are well-documented with XML comments


## Object Operations Coverage

The library provides comprehensive coverage of object operations:

| Category | Functions |
|----------|-----------|
| **Null Checking** | IsNull, IsNotNull (obsolete shims: removed in 8.3.3 by mistake, restored in 8.4.0; use `is null` / `is not null`) |
| **Default Value Checking** | IsDefault, IsNotDefault |
| **Combined Checking** | IsNullDefault, IsNotNullDefault |
| **Collection Checking** | IsNullEmpty, IsNotNullEmpty |
| **Collection Null Operations** | AllNull, AnyNull, AllNotNull, AnyNotNull |
| **Collection Default Operations** | AllDefault, AnyDefault, AllNotDefault, AnyNotDefault |
| **Collection Combined Operations** | AllNullDefault, AnyNullDefault, AllNotNullDefault, AnyNotNullDefault |
| **Field Validation** | IsValidField, AllValidFields, AnyValidField, IsNotValidField, AllNotValidFields, AnyNotValidField |
| **Property Operations** | AllPropertiesDefault, AnyPropertiesDefault, AllPropertiesNotDefault, AnyPropertiesNotDefault |
| **Collection Property Operations** | AllPropertiesDefaults, AnyPropertiesDefaults, AllPropertiesNotDefaults, AnyPropertiesNotDefaults |
| **Object Manipulation** | ChangeTimeZoneAllProperty, Copy |


## Technical Details

- **Reflection Usage**: Uses reflection to find the properties of a type, and compiled accessors cached per type to read and write them (see Performance Considerations); `ChangeTimeZoneAllProperty` reads and writes them through reflection
- **Property Caching**: Implements caching of property information to improve performance, per type, with the types held weakly
- **Default Value Comparison**: Uses `EqualityComparer<T>.Default` for type-safe default value comparison
- **Null Propagation**: Implements null-safe property access throughout the API
- **Collection Processing**: Processes collections of objects with property evaluation
- **DateTime Handling**: Includes specialized handling for DateTime properties
- **Object Copying**: Implements shallow copying of objects through the compiled property accessors
- **Extension Method Pattern**: Implements all functionality as extension methods for better integration with existing code
- **Memory Efficiency**: Optimizes reflection operations to minimize memory allocations
