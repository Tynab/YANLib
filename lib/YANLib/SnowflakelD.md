### YANLib.Snowflake - Distributed Unique ID Generator


## Overview

`YANLib.Snowflake` provides a robust implementation of the Snowflake ID algorithm for generating distributed, time-ordered unique identifiers in C# applications. The Snowflake algorithm, originally developed by Twitter, creates 64-bit IDs that are composed of a timestamp, worker ID, datacenter ID, and sequence number, making them suitable for distributed systems where unique, sortable IDs are required.


## Features

The library offers several key capabilities:

### ID Generation

- **Numeric IDs**: Generate 64-bit unique IDs based on the Snowflake algorithm
- **String Representations**: Convert IDs to alphabetic (base-26) or alphanumeric (base-36) formats
- **Time-Ordered**: IDs are sortable by creation time due to the timestamp component
- **Distributed Support**: Worker ID and datacenter ID components ensure uniqueness across distributed systems
- **Predefined Bit Allocation Strategies**: Choose from optimized bit allocation patterns for different use cases
- **Customizable Bit Allocation**: Flexible configuration of bits for worker ID, datacenter ID, and sequence components

### ID Component Extraction

- **Timestamp Extraction**: Extract the creation time from an existing ID
- **Worker ID Extraction**: Extract the worker ID component from an ID
- **Datacenter ID Extraction**: Extract the datacenter ID component from an ID
- **Format Support**: Extract components from numeric, alphabetic, or alphanumeric IDs; invalid strings (empty, lower-case or other characters outside the alphabet, larger than 64 bits) are rejected with `ArgumentException`
- **Strategy-Aware Extraction**: Extract components using the same bit allocation strategy used for generation
- **Bit Allocation Awareness**: Component extraction with matching bit allocation configuration

### Thread Safety

- **Synchronized Access**: Thread-safe implementation for concurrent ID generation
- **Clock Drift Handling**: A step back of the system clock of up to 5 ms is waited out; a larger one throws `InvalidOperationException`
- **One Epoch per Generator**: After the first ID, a call with another `timestampEpoch` throws `ArgumentException`, because IDs with different epochs could be equal
- **Sequence Overflow**: Automatic handling of sequence overflow within the same millisecond


## Usage Examples

### Basic ID Generation

```csharp
// Create an ID generator with worker ID 1 and datacenter ID 1
var generator = new IdGenerator(1, 1);

// Generate a numeric ID
long id = generator.NextId();
// Example: 6982190104624234496

// Generate an alphabetic ID (base-26, A-Z)
string alphabeticId = generator.NextIdAlphabetic();
// Example: "BPNHEBKDMGLCQ"

// Generate an alphanumeric ID (base-36, 0-9, A-Z)
string alphanumericId = generator.NextIdAlphanumeric();
// Example: "1Z9DHPKW0S"
```

### Using Predefined Bit Allocation Strategies

```csharp
// Default strategy (5-5-13): Balanced approach for most applications
var defaultGenerator = new IdGenerator(1, 1, BitAllocationStrategy.Default);

// MoreDistributed strategy (10-10-3): Optimized for systems with many workers and datacenters
var distributedGenerator = new IdGenerator(100, 200, BitAllocationStrategy.MoreDistributed);

// HighVolume strategy (2-2-19): Optimized for generating many IDs per millisecond on few nodes
var highVolumeGenerator = new IdGenerator(1, 1, BitAllocationStrategy.HighVolume);

// Balanced strategy (8-8-7): Middle ground between distribution and sequence capacity
var balancedGenerator = new IdGenerator(50, 50, BitAllocationStrategy.Balanced);

// Generate IDs with different strategies
long defaultId = defaultGenerator.NextId();
long distributedId = distributedGenerator.NextId();
long highVolumeId = highVolumeGenerator.NextId();
long balancedId = balancedGenerator.NextId();
```

### Using Custom Epoch

```csharp
// Create an ID generator with worker ID 2, datacenter ID 3
var generator = new IdGenerator(2, 3);

// Define a custom epoch (e.g., January 1, 2020 00:00:00 UTC)
long customEpoch = 1577836800000; // milliseconds since Unix epoch

// Generate an ID with custom epoch
long id = generator.NextId(customEpoch);

// Generate string representations with custom epoch
string alphabeticId = generator.NextIdAlphabetic(customEpoch);
string alphanumericId = generator.NextIdAlphanumeric(customEpoch);

// The epoch must not be later than the current time nor 2^41 ms (about 69.7 years) or more before it, so that the
// time since the epoch fits the 41-bit timestamp field; otherwise these methods throw ArgumentOutOfRangeException
// (ParamName "timestampEpoch") and the generator's sequence is left as it was
```

### Customizing Bit Allocation Manually

```csharp
// Default bit allocation (5 bits for worker ID, 5 bits for datacenter ID, 13 bits for sequence)
var defaultGenerator = new IdGenerator(1, 1);

// Custom bit allocation for more workers and datacenters, fewer sequences
// 10 bits for worker ID (0-1023), 10 bits for datacenter ID (0-1023), 3 bits for sequence (0-7)
// The sequence argument is the sequence number of the first ID (0 to 7 here); later milliseconds start again at 0
var distributedGenerator = new IdGenerator(
    workerId: 100,
    datacenterId: 200,
    sequence: 0,
    workerIdBits: 10,
    datacenterIdBits: 10,
    sequenceBits: 3
);

// Custom bit allocation for high-volume sequence generation
// 2 bits for worker ID (0-3), 2 bits for datacenter ID (0-3), 19 bits for sequence (0-524,287)
var highVolumeGenerator = new IdGenerator(
    workerId: 1,
    datacenterId: 1,
    sequence: 0,
    workerIdBits: 2,
    datacenterIdBits: 2,
    sequenceBits: 19
);

// Generate IDs with custom bit allocation
long distributedId = distributedGenerator.NextId();
long highVolumeId = highVolumeGenerator.NextId();
```

### Extracting Components from IDs

```csharp
// Extract components from a numeric ID
long id = 6982190104624234496;
var components = IdGenerator.ExtractIdComponents(id);

DateTime timestamp = components.Timestamp;
long workerId = components.WorkerId;
long datacenterId = components.DatacenterId;

Console.WriteLine($"Timestamp: {timestamp}");
Console.WriteLine($"Worker ID: {workerId}");
Console.WriteLine($"Datacenter ID: {datacenterId}");

// Extract components using a specific bit allocation strategy
var strategicComponents = IdGenerator.ExtractIdComponents(
    id,
    BitAllocationStrategy.MoreDistributed
);

// Extract components from an ID with custom bit allocation
// (since 9.0.0 there is no sequence parameter; the third positional argument is workerIdBits)
var customComponents = IdGenerator.ExtractIdComponents(
    id: id,
    timestampEpoch: IdGenerator.TIMESTAMP_EPOCH,
    workerIdBits: 10,
    datacenterIdBits: 10,
    sequenceBits: 3
);

// The sequence is not part of the returned tuple; read it from the low bits of the ID
long sequence = id & ((1L << 13) - 1); // default allocation: 13 sequence bits

// Extract components from an alphabetic ID
string alphabeticId = "BPNHEBKDMGLCQ";
var alphabeticComponents = IdGenerator.ExtractIdAlphabeticComponents(alphabeticId);

// Extract components from an alphanumeric ID
string alphanumericId = "1Z9DHPKW0S";
var alphanumericComponents = IdGenerator.ExtractIdAlphanumericComponents(alphanumericId);

// Invalid strings are rejected instead of producing a wrong ID
try
{
    IdGenerator.ExtractIdAlphanumericComponents("1z9dhpkw0s"); // lower case is not part of the alphabet
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.ParamName); // "id"
}
```

### Multiple Generator Instances

```csharp
// Create generators for different services or nodes
var userIdGenerator = new IdGenerator(1, 1);
var orderIdGenerator = new IdGenerator(2, 1);
var productIdGenerator = new IdGenerator(3, 1);

// Generate IDs for different entities
long userId = userIdGenerator.NextId();
long orderId = orderIdGenerator.NextId();
long productId = productIdGenerator.NextId();

// Generate string representations for different entities
string userAlphanumericId = userIdGenerator.NextIdAlphanumeric();
string orderAlphanumericId = orderIdGenerator.NextIdAlphanumeric();
string productAlphanumericId = productIdGenerator.NextIdAlphanumeric();
```

### High-Volume ID Generation

```csharp
// Create a generator for high-volume ID generation using the HighVolume strategy
var generator = new IdGenerator(1, 1, BitAllocationStrategy.HighVolume);

// Generate multiple IDs in a loop
var ids = new List<long>();

for (int i = 0; i < 1000; i++)
{
    ids.Add(generator.NextId());
}

// Generate multiple IDs in parallel (thread-safe)
var parallelIds = Enumerable.Range(0, 1000)
    .AsParallel()
    .Select(_ => generator.NextId())
    .ToList();
```

### Error Handling

```csharp
// Handle invalid worker ID
try
{
    var generator = new IdGenerator(32, 1); // Worker ID must be between 0 and 31
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message); // "Worker ID must be between 0 and 31, but got 32. (Parameter 'workerId')"
}

// Handle invalid datacenter ID
try
{
    var generator = new IdGenerator(1, 32); // Datacenter ID must be between 0 and 31
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message); // "Datacenter ID must be between 0 and 31, but got 32. (Parameter 'datacenterId')"
}

// Handle invalid bit allocation
try
{
    var generator = new IdGenerator(1, 1, 0, 10, 10, 10); // Total bits must be 23
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message); // "The total bits allocated for worker ID, datacenter ID, and sequence must equal 23."
}

// Handle invalid worker ID for a specific strategy
try
{
    var generator = new IdGenerator(1500, 1, BitAllocationStrategy.MoreDistributed); // Worker ID must be between 0 and 1023
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message); // "Worker ID must be between 0 and 1023, but got 1500. (Parameter 'workerId')"
}

// Handle an invalid initial sequence (ArgumentOutOfRangeException derives from ArgumentException)
try
{
    var generator = new IdGenerator(1, 1, 8192); // Sequence must be between 0 and 8191 with 13 sequence bits
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.ParamName); // "sequence"
}

// Handle clock moving backwards
// This would occur if the system clock is adjusted backwards while the application is running.
// A step back of up to 5 ms (an NTP correction, for example) is waited out: NextId waits until the
// clock is back at the time of the previous ID and then goes on. A larger step back throws an
// InvalidOperationException, to prevent duplicate IDs. The first call on a new generator never throws it,
// so the check matters for a long-lived generator that is created once and reused
var sharedGenerator = new IdGenerator(1, 1);
long firstId = sharedGenerator.NextId(); // Never throws it: there is no earlier ID yet

// ... later, after the system clock was set back ...
try
{
    long nextId = sharedGenerator.NextId();
}
catch (InvalidOperationException ex)
{
    // Printed only when the clock is now more than 5 ms earlier than when firstId was made:
    Console.WriteLine(ex.Message); // "Clock moved backwards by 1200 ms, more than the 5 ms that NextId waits out. ..."
}

// One generator, one epoch
// IDs with different epochs can be equal, so every ID of a generator uses the epoch of its first ID
try
{
    long otherEpochId = sharedGenerator.NextId(1577836800000);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.ParamName); // "timestampEpoch" (use another IdGenerator for another epoch)
}
```


## Changes in 9.0.0

- The `Extract*` overloads with custom bit counts no longer take the ignored `sequence` parameter: the signature is `ExtractIdComponents(long id, long timestampEpoch = TIMESTAMP_EPOCH, int workerIdBits = 5, int datacenterIdBits = 5, int sequenceBits = 13)`, and the same for the alphabetic and alphanumeric variants with a `string` ID. A call that passed `sequence` by name, or by position together with all three bit counts (`ExtractIdComponents(id, epoch, 0, 10, 10, 3)`), no longer compiles; drop the sequence argument. **Check shorter positional calls by hand**: `ExtractIdComponents(id, epoch, 0)`, `(id, epoch, 0, 5)` and `(id, epoch, 0, 5, 5)` still compile, but the 0 is now read as `workerIdBits`; most such calls throw `ArgumentException` because the bits no longer add up to 23, and a call whose shifted values happen to add up to 23 decodes with other bit counts. Search for `ExtractId` calls with a third positional argument before upgrading.
- The `[Obsolete]` strategy overloads that took `sequence` are removed; call `ExtractIdComponents(id, strategy, timestampEpoch)` instead.
- A generator keeps the epoch of its first ID: a later `NextId`, `NextIdAlphabetic` or `NextIdAlphanumeric` call with another `timestampEpoch` throws `ArgumentException` (`ParamName` `"timestampEpoch"`) and leaves the generator as it was. In 8.x the IDs of one generator could mix epochs and repeat each other.
- A step back of the system clock of up to 5 ms is waited out instead of throwing; a larger step back still throws `InvalidOperationException`, whose message now gives how far the clock moved back.
- The ID layout is unchanged: 41 timestamp bits and 23 bits for worker ID, datacenter ID and sequence, with no reserved sign bit. IDs from 8.x and 9.0 sort and decode the same way.

## Changes since 8.3.3

- `NextId`, `NextIdAlphabetic` and `NextIdAlphanumeric` throw `ArgumentOutOfRangeException` (`ParamName` `"timestampEpoch"`) when `timestampEpoch` is later than the current time, or 2^41 ms (about 69.7 years) or more before it, so that the time since the epoch does not fit the 41-bit timestamp field. 8.3.3 returned a negative ID (an epoch in the future) or a wrapped ID (an epoch too far in the past) from `NextId`, and its string forms threw `IndexOutOfRangeException` for a negative ID. The check runs before the generator's state changes, so a failing call uses up no sequence number.
- `ExtractIdComponents` (and the alphabetic/alphanumeric variants) read the 41-bit timestamp field unsigned. An ID generated 2^40 ms (about 34.8 years) or more after its epoch has the sign bit set; 8.3.3 read its timestamp 2^41 ms (about 69.7 years) too early (for example `NextId(0L)`, the Unix epoch, decoded to a date in 1957). The timestamp of a negative ID that 8.3.3 generated for an epoch in the future, which has no valid timestamp, now decodes differently.
- When the sequences of a millisecond are used up, the generator waits for the next millisecond with `SpinWait` instead of a busy loop at 100% CPU; the IDs are the same. In one measurement (`BitAllocationStrategy.MoreDistributed`, 8 IDs per millisecond, 16,000 IDs) the loop took about 2.3 s instead of 2.0 s, and about 0.1 s of CPU time instead of 2.0 s.
- The fixes to the constructor's sequence, the `Extract*` methods and the string IDs are described in the sections above.
- New in 8.4.0: `ExtractIdComponents(long id, BitAllocationStrategy strategy, long timestampEpoch = TIMESTAMP_EPOCH)`, and the same for `ExtractIdAlphabeticComponents` and `ExtractIdAlphanumericComponents` with a `string` ID, without the ignored `sequence` parameter. The strategy overloads that take `sequence` are `[Obsolete]` (a warning, CS0618) and are chosen only when a `sequence` argument is passed, by position or by name (`timestampEpoch` can still be left out then); they return the same components. Calls that pass no `sequence` bind to the new overloads without a warning. The overloads with custom bit counts keep their ignored `sequence` parameter without a warning: a sequence-free overload would take over calls such as `ExtractIdComponents(id, epoch, 0, 5, 5)`, which pass `sequence` by position as an `int`, and read the 0 as `workerIdBits` (see ROADMAP.md in the repository).


## Performance Considerations

- **Thread Safety**: The implementation uses a lock to ensure thread safety, which may impact performance in highly concurrent scenarios
- **ID Generation Speed**: Can generate thousands of IDs per second on modern hardware
- **String Conversion**: Converting to alphabetic or alphanumeric formats adds some overhead compared to numeric IDs
- **Memory Usage**: The generator has a small memory footprint, using only a few fields to track state
- **Clock Synchronization**: For distributed systems, ensure clocks are synchronized to prevent issues with timestamp ordering
- **Bit Allocation Trade-offs**: Consider the trade-offs between number of workers/datacenters and sequence capacity when customizing bit allocation
- **Strategy Selection**: Choose the appropriate predefined strategy based on your system's scale and throughput requirements
- **Debugging Support**: The thin public facade is marked `DebuggerHidden` and `DebuggerStepThrough`, so the debugger steps from your code straight into the implementation (`YANLib.Implementation`), whose code you can step through


## Implementation Details

- **ID Structure**: 64-bit IDs composed of timestamp (41 bits) and configurable bits for datacenter ID, worker ID, and sequence (total 23 bits)
- **Epoch**: Default epoch is January 1, 2023 00:00:00 UTC (1,672,531,200,000 milliseconds since Unix epoch)
- **Sequence**: The first ID uses the sequence passed to the constructor (0 by default, validated against the sequence bits); further IDs in the same millisecond increment it, and each new millisecond starts again at 0
- **Sequence Overflow**: When sequence exceeds maximum value within the same millisecond, the generator waits for the next millisecond (with `SpinWait`, which pauses, then yields the processor and sleeps, instead of a busy loop at 100% CPU while it holds the lock; a sleep can end a fraction of a millisecond after the clock has moved on)
- **Epoch Range**: The time since `timestampEpoch` must fit the 41-bit timestamp field (0 to 2^41 - 1 ms, about 69.7 years); `NextId`, `NextIdAlphabetic` and `NextIdAlphanumeric` throw `ArgumentOutOfRangeException` for an epoch later than the current time or 2^41 ms or more before it. From 2^40 ms (about 34.8 years; with the default epoch, from November 2057) the timestamp reaches the sign bit, so the ID is negative; `ExtractIdComponents` reads the timestamp field unsigned, so it still decodes such an ID correctly
- **Clock Drift**: When the system clock moves back by up to 5 ms, `NextId` waits until it reaches the time of the previous ID again; when it moves back further, `NextId` throws an `InvalidOperationException` to prevent duplicate IDs
- **Epoch per Generator**: The first ID fixes the generator's epoch; a later call with another `timestampEpoch` throws `ArgumentException` (`ParamName` `"timestampEpoch"`) and changes nothing
- **Base Conversion**: Implements custom base-26 (alphabetic, `A` = 0) and base-36 (alphanumeric) conversion for string representations; a negative ID (its timestamp reaches the sign bit, see Epoch Range) is encoded as its unsigned 64-bit value, so it still uses only the alphabet and converts back to the same ID
- **Component Extraction**: Provides methods to extract the original components from an ID
- **Bit Allocation**: Supports both predefined strategies and customizable bit allocation between worker ID, datacenter ID, and sequence components


## Snowflake ID Structure

The Snowflake algorithm generates 64-bit IDs with the following default structure:

| Component | Bits | Description | Range
|-----|-----|-----|-----
| **Timestamp** | 41 bits | Milliseconds since epoch | ~69 years
| **Datacenter ID** | 5 bits | Identifier for the datacenter | 0-31
| **Worker ID** | 5 bits | Identifier for the worker/process | 0-31
| **Sequence** | 13 bits | Sequence number within the same millisecond | 0-8,191


With predefined bit allocation strategies, you can choose from optimized configurations:

| Strategy | Worker ID Bits | Datacenter ID Bits | Sequence Bits | Worker Range | Datacenter Range | Sequence Range | Use Case
|-----|-----|-----|-----|-----|-----|-----|-----
| Default | 5 | 5 | 13 | 0-31 | 0-31 | 0-8,191 | General purpose
| MoreDistributed | 10 | 10 | 3 | 0-1,023 | 0-1,023 | 0-7 | Large distributed systems
| HighVolume | 2 | 2 | 19 | 0-3 | 0-3 | 0-524,287 | High throughput on few nodes
| Balanced | 8 | 8 | 7 | 0-255 | 0-255 | 0-127 | Medium-scale systems

You can also create custom bit allocations to suit your specific needs, as long as the total bits equals 23.


## Technical Details

- **Bit Manipulation**: Uses bit shifting and masking operations to compose and extract ID components
- **Thread Synchronization**: Implements a lock-based synchronization mechanism for thread safety
- **Clock Handling**: Includes logic to handle clock drift and sequence overflow
- **Base Conversion**: Implements custom algorithms for converting between numeric and string representations
- **Component Extraction**: Uses bit manipulation to extract the original components from an ID
- **Error Handling**: Includes validation for worker ID, datacenter ID, sequence, bit allocation ranges, the `timestampEpoch` range and the alphabetic / alphanumeric ID strings
- **Bit Allocation Validation**: Ensures the total bits allocated equals 23 (41 bits for timestamp + 23 bits = 64 bits total)
- **Strategy Implementation**: Encapsulates bit allocation patterns in an enum for simplified configuration
- **Debugging Support**: Includes attributes to improve debugging experience
