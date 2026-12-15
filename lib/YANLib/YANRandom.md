### YANRandom - Random Value Generation Utility Library


## Overview

`YANRandom` is a comprehensive utility library that provides extension methods and utility functions for generating random values of various types in C# applications. It extends the functionality of the built-in `System.Random` class with methods to generate random values for a wide range of data types, including numeric types, booleans, characters, strings, and dates.


## Features

The library is organized into several functional categories:

### Random Value Generation

- **Numeric Types**: Generate random values for all numeric types (byte, sbyte, short, ushort, int, uint, long, ulong, nint, nuint, float, double, decimal)
- **Boolean Values**: Generate random boolean values
- **DateTime Values**: Generate random DateTime values within specified ranges
- **Character and String Values**: Generate random characters and strings

### Range-Based Generation

- **Min/Max Constraints**: Generate random values within specified ranges
- **Default Ranges**: Use sensible defaults when ranges are not specified
- **Type-Safe Ranges**: Ensure generated values respect the constraints of their types

### Collection Operations

- **Random Value Collections**: Generate collections of random values of specified types
- **Random Sampling**: Select random values from existing collections
- **Duplicate Control**: Option to allow or prevent duplicates in generated collections
- **Stable Results**: `GenerateRandoms` returns an array: every value is drawn once, so enumerating the result twice gives the same values (since 9.0.0; 8.x returned a lazy sequence that drew new values, in parallel for 1,000+ values, on every enumeration)
- **Not for Secrets**: The values come from `System.Random` and are not cryptographically secure; use `System.Security.Cryptography.RandomNumberGenerator` for passwords, tokens and keys

### Type Flexibility

- **Generic Support**: Generate random values of any unmanaged type
- **Nullable Types**: Support for generating nullable random values
- **Type Conversion**: Automatic conversion between different types
- **Object Collections**: Process collections of objects of any type


## Usage Examples

### Basic Random Value Generation

```csharp
// Create a random number generator
var random = new Random();

// Generate random values of various types
int randomInt = random.NextInt(); // Random int (full range)
int boundedInt = random.NextInt(1, 100); // Random int between 1 (inclusive) and 100 (exclusive)
double randomDouble = random.NextDouble(); // Random double between 0.0 and 1.0
double boundedDouble = random.NextDouble(-10.5, 10.5); // Random double in range
decimal randomDecimal = random.NextDecimal(); // Random decimal in [0, 1), uniformly distributed (28 decimal places)
bool randomBool = random.NextBool(); // Random boolean (true or false)
byte randomByte = random.NextByte(0, 255); // Random byte in range
DateTime randomDate = random.NextDateTime(); // Random DateTime
DateTime boundedDate = random.NextDateTime(
    new DateTime(2023, 1, 1), 
    new DateTime(2023, 12, 31)); // Random date in 2023
char randomChar = random.NextChar(); // Random lowercase letter
char boundedChar = random.NextChar('a', 'f'); // Random character in ['a', 'f'): 'a' to 'e' (min if min == max, '\0' if min > max)
string randomString = random.NextString(10); // Random string of 10 lowercase letters
```

### Using Static Methods for Unmanaged Types

```csharp
// Generate random values of specific types
int randomInt = YANRandom.GenerateRandom<int>(); // Random int
int boundedInt = YANRandom.GenerateRandom<int>(1, 100); // Random int in [1, 100)
float randomFloat = YANRandom.GenerateRandom<float>(); // Random float
double boundedDouble = YANRandom.GenerateRandom<double>(-10.5, 10.5); // Random double in [-10.5, 10.5)
DateTime randomDate = YANRandom.GenerateRandom<DateTime>(); // Random DateTime
bool randomBool = YANRandom.GenerateRandom<bool>(); // Random boolean

// Generate random values from collections
var numbers = new[] { 1, 2, 3, 4, 5 };
int randomNumber = numbers.GenerateRandom(); // Random element from the array

// Using params for convenience
int randomFromParams = YANRandom.GenerateRandom(1, 2, 3, 4, 5); // Random element from params
int oneOfTwo = YANRandom.GenerateRandom(new[] { 1, 100 }); // 1 or 100: two values must be passed as an array
```

Two typed bounds, as in `GenerateRandom<int>(1, 100)` or `GenerateRandom(date1, date2)`, select the range overload `GenerateRandom<T>(T min, T max)`: the result is in [min, max) for the numeric types, `DateTime` and `char`, and is `min` or `max` for other types such as `bool`, `Guid` or enums. Up to version 8.3.3, which had no such overload, these calls compiled to the params overload and returned one of the two arguments. A two-bound call that names one or both bounds, such as `GenerateRandom<Guid>(min: a, max: b)` or `GenerateRandom<Guid>(a, max: b)`, compiled to `GenerateRandom<T>(object? min, object? max)` instead, which ignores the bounds of a `bool`, `Guid` or enum and returned a random `bool`, `Guid.Empty` or, for most enums, the zero value; such a call now returns `min` or `max` as well. A call with one named bound, such as `GenerateRandom<Guid>(max: b)`, still binds to the `object?` overload. Code compiled against 8.3.3 keeps the old behaviour until it is recompiled.

### Generating Collections of Random Values

```csharp
// Generate collections of random values
IEnumerable<int> randomInts = YANRandom.GenerateRandoms<int>(size: 10); // 10 random ints
IEnumerable<double> randomDoubles = YANRandom.GenerateRandoms<double>(-10.5, 10.5, 5); // 5 random doubles in [-10.5, 10.5)
IEnumerable<DateTime> randomDates = YANRandom.GenerateRandoms<DateTime>(size: 3); // 3 random dates

// Generate random values from an existing collection
var numbers = new[] { 1, 2, 3, 4, 5 };
IEnumerable<int> randomSelection = numbers.GenerateRandoms(size: 10); // 10 random elements (with duplicates)
IEnumerable<int> uniqueRandoms = numbers.GenerateRandoms(size: 5, allowDuplicates: false); // All 5 elements in random order

// Generate random values from a non-generic collection
ArrayList list = [1, 2, 3, 4, 5];
IEnumerable<int> randomFromList = list.GenerateRandoms<int>(size: 3); // 3 random elements from ArrayList
```

### Working with Nullable Types

```csharp
// Generate nullable random values
int? nullableInt = YANRandom.GenerateRandom<int?>(); // Random nullable int (non-null)
double? nullableDouble = YANRandom.GenerateRandom<double?>(); // Random nullable double (non-null)
DateTime? nullableDate = YANRandom.GenerateRandom<DateTime?>(); // Random nullable DateTime (non-null)

// Generate collections of nullable random values
IEnumerable<int?> nullableInts = YANRandom.GenerateRandoms<int?>(size: 10); // 10 random nullable ints
IEnumerable<double?> nullableDoubles = YANRandom.GenerateRandoms<double?>(size: 5); // 5 random nullable doubles
```

### Working with Object Collections

```csharp
// Generate random values from collections of objects
var objectCollection = new object[] { 1, "2", 3.5, "4", 5 };
int randomInt = objectCollection.GenerateRandom<int>(); // Random int from the collection
IEnumerable<int> randomInts = objectCollection.GenerateRandoms<int>(size: 10); // 10 random ints from the collection

// Generate random values from mixed-type collections
var mixedTypes = new object[] { 1, "2.5", 3.7, "four", null };
double randomDouble = mixedTypes.GenerateRandom<double>(); // Random double from valid elements
IEnumerable<double> randomDoubles = mixedTypes.GenerateRandoms<double>(size: 5); // 5 random doubles from valid elements
```

### Advanced Usage Examples

```csharp
// Generate a large collection of random values (an array, drawn once)
IEnumerable<int> largeCollection = YANRandom.GenerateRandoms<int>(size: 10000); // 10,000 random ints

// Generate random values with custom min/max for different types
byte randomByte = YANRandom.GenerateRandom<byte>(10, 20); // Random byte in [10, 20)
short randomShort = YANRandom.GenerateRandom<short>(-100, 100); // Random short in [-100, 100)
long randomLong = YANRandom.GenerateRandom<long>(long.MinValue / 2, long.MaxValue / 2); // Random long in range

// Generate random values from a collection with no duplicates
var sourceCollection = Enumerable.Range(1, 100).ToList();
var uniqueSample = sourceCollection.GenerateRandoms(size: 50, allowDuplicates: false); // 50 unique random elements

// Generate random values from a non-generic collection with type conversion
ArrayList mixedList = [1, "2", 3.5, "4.7"];
IEnumerable<double> convertedRandoms = mixedList.GenerateRandoms<double>(size: 10); // 10 random doubles

// Generate random values with custom object parsing
var customObjects = new object[] { "1.1", 2, "3.3", 4 };
float randomFloat = customObjects.GenerateRandom<float>(); // Random float from parsed objects
```


## Changes in 9.0.0

- `NextString` uses the `Random` you pass for every character, so a seeded instance gives the same string every time.
- `GenerateRandoms` returns an array drawn once instead of a lazy sequence that drew new values (in parallel for 1,000+ values) on each enumeration; `.Count()` followed by a loop now sees the same values.
- A call without a `max` covers the whole range of the integer types, `DateTime` and `char`, `MaxValue` included.
- Sampling without duplicates is a partial Fisher-Yates shuffle, O(n + size).
- The docs state that none of these methods is cryptographically secure.

## Performance Considerations

- **Sampling**: `GenerateRandoms(size, allowDuplicates: false)` runs a partial Fisher-Yates shuffle on one copy of the input, so it costs O(n + size) (8.x removed each picked element from a list, O(n × size))
- **Type Conversion**: The library handles type conversion internally, minimizing the need for explicit casting
- **Null Handling**: All methods handle null inputs gracefully, returning appropriate default values rather than throwing exceptions
- **Range Validation**: Methods validate min/max ranges and return default values for invalid ranges (min greater than max); min equal to max returns min
- **Half-Open Ranges**: Every range is [min, max): max is never returned, also not through floating-point rounding. Without a `max` (a `null` bound), the integer types, `DateTime` and `char` cover their whole range including `MaxValue` (since 9.0.0; 8.x never returned `MaxValue`, so `GenerateRandom<byte>()` was never 255)
- **Debugging Support**: The thin public facade is marked `DebuggerHidden` and `DebuggerStepThrough`, so the debugger steps from your code straight into the implementation (`YANLib.Implementation`), whose code you can step through


## Implementation Details

- **Extension Methods**: All operations are implemented as extension methods for better integration with existing code
- **Generic Type Support**: Methods use generic type parameters to support various types
- **Null Safety**: All methods are designed to be null-safe, handling null inputs gracefully
- **Partial Classes**: Uses partial classes to organize functionality by category:

    - Core functionality (YANRandom.cs)
    - Collection operations (YANRandom.Collection.cs)
    - Generic operations (YANRandom.Generic.cs)
    - Nullable operations (YANRandom.Nullable.cs)

- **Internal Implementation**: Core implementation details are separated from the public API for better maintainability


## Random Value Generation Coverage

The library provides comprehensive coverage of random value generation:

| Category | Functions |
|----------|-----------|
| **Numeric Types** | NextByte, NextSbyte, NextShort, NextUshort, NextInt, NextUint, NextLong, NextUlong, NextNint, NextNuint, NextSingle, NextDouble, NextDecimal |
| **Boolean** | NextBool |
| **DateTime** | NextDateTime |
| **Text** | NextChar, NextChar(char min, char max), NextString |
| **Generic** | GenerateRandom<T>, GenerateRandom<T>(T min, T max) |
| **Collections** | GenerateRandoms<T> |
| **Collection Sampling** | GenerateRandom, GenerateRandoms |
| **Nullable Types** | Support for generating nullable random values |
| **Range Control** | Min/max parameters for all numeric types |


## Technical Details

- **Random Number Generation**: Extends `System.Random` with additional methods for various data types
- **Range Validation**: Implements boundary checking to ensure generated values stay within specified ranges
- **Type-Specific Generation**: Uses specialized methods for each primitive type to ensure proper range and distribution
- **DateTime Generation**: Generates a whole number of ticks in [min, max), keeping sub-second precision and the Kind of min
- **String Generation**: Implements character-based random string generation with configurable length
- **Collection Sampling**: Picks uniformly random indexes (without duplicates, a partial Fisher-Yates shuffle of a copy of the collection)
- **Duplicate Control**: Implements tracking mechanism to prevent duplicates when requested
- **Thread Safety**: The static `GenerateRandom`/`GenerateRandoms` methods use `Random.Shared`, which is thread-safe; the `Next...` extension methods use the `Random` instance you pass, which, like any `System.Random`, must not be shared between threads without locking. `NextString` draws its length (when `size` is `null`) and every character from the instance you pass, so a seeded `Random` gives reproducible strings (since 9.0.0; 8.x drew the characters from `Random.Shared`)
- **Generic Implementation**: Uses generic type parameters with constraints to support various types
