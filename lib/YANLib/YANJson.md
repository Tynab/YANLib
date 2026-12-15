### YANJson - JSON Serialization Utility Library


## Overview

`YANJson` is a comprehensive utility library that provides extension methods for JSON serialization and deserialization in C# applications. It offers a simplified API for converting objects to and from JSON format, with support for both single objects and collections, and handles both string and byte array representations.


## Features

The library is organized into several functional categories:

### Single Object Operations

- **Object Serialization**: Convert objects to JSON strings or byte arrays
- **Object Deserialization**: Convert JSON strings or byte arrays to strongly-typed objects
- **Default Formatting**: Automatic camel case property naming for serialization
- **Error Handling**: Malformed JSON, or JSON that does not match the target type, deserializes to `null`/`default`; `TryDeserialize` and `TryDeserializeFromBytes` (since 9.0.0) tell that apart from the valid JSON text `null`

### Collection Operations

- **Collection Serialization**: Convert collections of objects to JSON strings or byte arrays
- **Collection Deserialization**: Convert collections of JSON strings or byte arrays to strongly-typed objects
- **Generic Collection Support**: Type-specific processing for generic collections
- **Non-Generic Collection Support**: Support for legacy `IEnumerable` collections

### Performance Optimizations

- **Byte Array Support**: Direct serialization to/from UTF-8 encoded byte arrays for better performance
- **Order Preservation**: Collection results are lazily evaluated and keep the input order
- **Default Options Caching**: Reuse of common serialization/deserialization options


## Usage Examples

### Single Object Operations

```csharp
// Serialize an object to a JSON string
var person = new Person { Id = 1, Name = "John Doe" };
string json = person.Serialize();
// Result: {"id":1,"name":"John Doe"}

// Serialize with custom options
var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = null, // Use original property names
    WriteIndented = true // Format with indentation
};

string prettyJson = person.Serialize(options);
// Result:
// {
//   "Id": 1,
//   "Name": "John Doe"
// }

// Serialize to UTF-8 byte array (more efficient for APIs)
byte[] jsonBytes = person.SerializeToBytes();

// Deserialize from JSON string
string personJson = "{\"id\":1,\"name\":\"John Doe\"}";
Person? deserializedPerson = personJson.Deserialize<Person>();
// Result: Person { Id = 1, Name = "John Doe" }

// Deserialize with case-insensitive property matching
string differentCaseJson = "{\"ID\":1,\"NAME\":\"John Doe\"}";
Person? caseInsensitivePerson = differentCaseJson.Deserialize<Person>();
// Result: Person { Id = 1, Name = "John Doe" }

// Deserialize from UTF-8 byte array
byte[] personJsonBytes = Encoding.UTF8.GetBytes("{\"id\":1,\"name\":\"John Doe\"}");
Person? byteDeserializedPerson = personJsonBytes.DeserializeFromBytes<Person>();
// Result: Person { Id = 1, Name = "John Doe" }

// Graceful error handling
string invalidJson = "{invalid json}";
Person? nullResult = invalidJson.Deserialize<Person>(); // Returns null instead of throwing

// Tell malformed JSON from the JSON text null (since 9.0.0)
bool ok = invalidJson.TryDeserialize<Person>(out var person); // false, person is null
bool okNull = "null".TryDeserialize<Person>(out var none); // true, none is null

// Only JSON errors are turned into null: a type that System.Text.Json cannot deserialize
// (NotSupportedException) and other exceptions propagate (since 9.0.0; 8.x swallowed every exception)
```

### Collection Operations

```csharp
// Serialize a collection of objects to JSON strings
var people = new List<Person>
{
    new Person { Id = 1, Name = "John Doe" },
    new Person { Id = 2, Name = "Jane Smith" },
    new Person { Id = 3, Name = "Bob Johnson" }
};

IEnumerable<string?>? jsonStrings = people.Serializes();
// Result: ["{"id":1,"name":"John Doe"}", "{"id":2,"name":"Jane Smith"}", "{"id":3,"name":"Bob Johnson"}"]

// Serialize a collection to byte arrays
IEnumerable<byte[]?>? jsonByteArrays = people.SerializesToBytes();

// Serialize with params syntax
IEnumerable<string?>? moreJsonStrings = YANJson.Serializes(
    new Person { Id = 1, Name = "John Doe" },
    new Person { Id = 2, Name = "Jane Smith" }
);

// Serialize non-generic collections
System.Collections.ArrayList legacyList = new()
{
    new Person { Id = 1, Name = "John Doe" },
    new Person { Id = 2, Name = "Jane Smith" }
};

IEnumerable<string?>? legacyJsonStrings = legacyList.Serializes();

// Deserialize a collection of JSON strings
var jsonCollection = new string?[]
{
    "{\"id\":1,\"name\":\"John Doe\"}",
    "{\"id\":2,\"name\":\"Jane Smith\"}",
    null, // Handles null values gracefully
    "{\"id\":3,\"name\":\"Bob Johnson\"}"
};

IEnumerable<Person?>? deserializedPeople = jsonCollection.Deserializes<Person>();
// Result: [Person { Id = 1, Name = "John Doe" }, Person { Id = 2, Name = "Jane Smith" }, null, Person { Id = 3, Name = "Bob Johnson" }]

// Deserialize with params syntax
IEnumerable<Person?>? morePeople = YANJson.Deserializes<Person>(
    "{\"id\":1,\"name\":\"John Doe\"}",
    "{\"id\":2,\"name\":\"Jane Smith\"}"
);

// Deserialize from byte arrays
var byteArrayCollection = new byte[]?[]
{
    Encoding.UTF8.GetBytes("{\"id\":1,\"name\":\"John Doe\"}"),
    Encoding.UTF8.GetBytes("{\"id\":2,\"name\":\"Jane Smith\"}"),
    null // Handles null values gracefully
};

IEnumerable<Person?>? bytesDeserializedPeople = byteArrayCollection.DeserializesFromBytes<Person>();
```

### Generic Collection Operations

```csharp
// Serialize a generic collection with specific type
IEnumerable<int?> numbers = new int?[] { 1, 2, null, 4, 5 };
IEnumerable<string?>? serializedNumbers = numbers.Serializes();
// Result: ["1", "2", null, "4", "5"]

// Serialize a generic collection to byte arrays
IEnumerable<byte[]?>? numberByteArrays = numbers.SerializesToBytes();

// Mixed type collections with nulls
var mixedPeople = new Person?[]
{
    new Person { Id = 1, Name = "John Doe" },
    null,
    new Person { Id = 3, Name = "Bob Johnson" }
};

IEnumerable<string?>? mixedJsonStrings = mixedPeople.Serializes();
// Result: ["{"id":1,"name":"John Doe"}", null, "{"id":3,"name":"Bob Johnson"}"]
```

### Advanced Usage Examples

```csharp
// Custom serialization options
var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    WriteIndented = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
};

// Serialize complex nested objects
var company = new Company
{
    Id = 1,
    Name = "Acme Corp",
    Employees = new List<Person>
    {
        new Person { Id = 1, Name = "John Doe" },
        new Person { Id = 2, Name = "Jane Smith" }
    }
};

string companyJson = company.Serialize(options);

// Large collections are processed lazily and in input order
var largePeopleList = Enumerable.Range(1, 10000)
    .Select(i => new Person { Id = i, Name = $"Person {i}" })
    .ToList();

// Lazily evaluated; the strings come back in the order of largePeopleList
IEnumerable<string?>? largeJsonCollection = largePeopleList.Serializes();

// Combining with LINQ for advanced scenarios
var processedData = people
    .Where(p => p.Id > 1)
    .Select(p => new { p.Name, UppercaseName = p.Name?.ToUpper() })
    .Serializes()
    .Where(json => json != null)
    .Select(json => json!.Contains("JANE") ? json : null)
    .ToList();
```


## Performance Considerations

- **Byte Array Operations**: Using `SerializeToBytes` and `DeserializeFromBytes` is more efficient when working with APIs that accept byte arrays
- **Collection Processing**: Collection methods are lazily evaluated on the enumerating thread and preserve input order; an exception thrown for one element surfaces directly (not wrapped in an `AggregateException`)
- **Default Options Caching**: The library caches commonly used serialization options to avoid recreating them for each operation
- **Error Handling**: Deserialization methods catch only `JsonException` (malformed JSON, or JSON that does not match the type) and return null/default for it; every other exception, such as `NotSupportedException` for an unsupported type, propagates, so a configuration bug is not hidden as a `null` result
- **Memory Efficiency**: The implementation is designed to minimize unnecessary memory allocations


## Implementation Details

- **Default Serialization Options**: Uses camel case property naming by default for serialization
- **Default Deserialization Options**: Uses case-insensitive property matching by default for deserialization
- **Null Handling**: All methods handle null inputs gracefully, returning null rather than throwing exceptions
- **Debugging Support**: The thin public facade is marked `DebuggerHidden` and `DebuggerStepThrough`, so the debugger steps from your code straight into the implementation (`YANLib.Implementation`), whose code you can step through
- **Extension Methods**: Implemented as extension methods for better integration with existing code
- **Partial Classes**: Uses partial classes to organize functionality by category


## JSON Serialization Coverage

The library provides comprehensive coverage of JSON serialization operations:

| Category | Functions |
|----------|-----------|
| **Object Serialization** | Serialize, SerializeToBytes |
| **Object Deserialization** | Deserialize<T>, DeserializeFromBytes<T>, TryDeserialize<T>, TryDeserializeFromBytes<T> |
| **Collection Serialization** | Serializes, SerializesToBytes |
| **Collection Deserialization** | Deserializes<T>, DeserializesFromBytes<T> |
| **Options Customization** | All methods support custom JsonSerializerOptions |
| **Non-Generic Collection Support** | Extension methods for IEnumerable |
| **Params Array Support** | Static methods with params object[] parameters |
| **Error Handling** | Deserialization turns `JsonException` into null/default; other exceptions propagate |


## Changes in 9.0.0

- Deserialization catches only `JsonException`; `NotSupportedException` and other exceptions propagate instead of becoming `null`.
- New `TryDeserialize<T>(string?, out T?, JsonSerializerOptions?)` and `TryDeserializeFromBytes<T>(byte[]?, out T?, JsonSerializerOptions?)` return `false` for malformed JSON and `true` for valid JSON, including the text `null`.
- The collection methods enumerate their input once (8.x enumerated it twice: once to check that it was not empty).

## Technical Details

- **JSON Serialization**: Uses `System.Text.Json` for modern, high-performance JSON processing
- **Default Options**: Configures default serialization options with camelCase property naming
- **Default Deserialization Options**: Uses case-insensitive property matching for more flexible deserialization
- **UTF-8 Encoding**: Implements direct byte array serialization/deserialization for better performance
- **Options Caching**: Caches commonly used serialization/deserialization options to avoid recreation
- **Exception Handling**: Catches `JsonException` only (since 9.0.0; 8.x caught every exception)
- **Sequential Collections**: Serializes/deserializes collections lazily and in input order (8.3.3 used unordered PLINQ for 1,000+ elements)
- **Memory Efficiency**: Minimizes memory allocations during serialization/deserialization operations
- **Extension Method Pattern**: Implements all functionality as extension methods for better integration with existing code

### Collectible AssemblyLoadContexts (plugins)

YANJson caches no types itself, but System.Text.Json does, so serializing or deserializing a type of a collectible `AssemblyLoadContext` (a plugin) with reflection-based metadata, the default, keeps that context from unloading. Two caches hold such a type (identified with a diagnostic probe on .NET 8.0.34):

- **The metadata cache of the `JsonSerializerOptions`**: each options instance caches the metadata of every type it handled. The options that YANJson uses when you pass none (camelCase for `Serialize` and `SerializeToBytes`, case-insensitive matching for `Deserialize` and `DeserializeFromBytes`, and the same for the collection methods) are static, so they keep every plugin type they handled for the life of the process. The same holds for `JsonSerializerOptions.Default` and for any options instance that stays alive. A `new JsonSerializerOptions()` whose settings equal those of a live instance (for example `JsonSerializerOptions.Default` once anything has used it) shares that instance's cache, so creating one per call does not help.
- **System.Text.Json's cache of compiled constructors and property accessors**: process-wide entries that expire one second after their last use but are removed only when System.Text.Json next builds the metadata of a type through reflection. Until then they keep the plugin's types alive, even after the options that used them are gone.

Measured with one `Serialize` or `Deserialize<T>` call of a plugin type, each case in its own process (the plugin loaded, used and unloaded on a thread that exits, then `GC.Collect` once a second): with YANJson's default options, with `JsonSerializerOptions.Default`, or with a `new JsonSerializerOptions()` equal to an instance that was still alive, the context was still loaded after 150 s, also while the host kept serializing its own types. With options of their own settings created for the call and then dropped (`new JsonSerializerOptions { MaxDepth = 17 }`), it was still loaded after 150 s while nothing else built metadata, and unloaded within 3 s when the host serialized one of its own types once a second with a new options instance of its own settings (each of those calls builds metadata). So such options release a plugin only after a later metadata build elsewhere in the process, at least a second later.

What releases the plugin right away is metadata generated at compile time in the plugin itself. With a source-generated context in the plugin assembly, for example `[JsonSerializable(typeof(PluginDto))] internal partial class PluginJsonContext : JsonSerializerContext { }`, pass options that use it, such as `dto.Serialize(new JsonSerializerOptions { TypeInfoResolver = PluginJsonContext.Default })` and `json.Deserialize<PluginDto>(new JsonSerializerOptions { TypeInfoResolver = PluginJsonContext.Default })` (or call `JsonSerializer` with the context or its `JsonTypeInfo`). In every measured case (YANJson `Serialize` and `Deserialize<T>`, `JsonSerializer.Serialize` with the context and `JsonSerializer.Deserialize` with its `JsonTypeInfo`, also while the host used `JsonSerializerOptions.Default` or held an options instance of its own), the context unloaded after 2 GC rounds. Do not keep such options beyond the plugin's lifetime: they reference its context.
