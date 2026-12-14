### YANExpression - Expression Building Utility Library


## Overview

`YANExpression` is a specialized utility library that simplifies working with expressions in C# applications. It provides methods for creating and manipulating strongly-typed expressions, particularly focused on property access. The library is designed to improve performance through expression caching while providing a clean, type-safe API for reflection-based operations.


## Features

The library offers several key capabilities:

### Expression Building

- **Property Access**: Create strongly-typed expressions for accessing properties on objects
- **Type Safety**: Generate expressions with proper type information
- **Value Type Handling**: Automatic boxing of value types to object
- **Properties Only**: Only properties are resolved; a name that matches no property throws `ArgumentException`, even when the type has a method of that name (`GetType`, `ToString`, `GetFullName`), so a resulting expression never invokes a method
- **Name Lookup**: Readable, non-indexer public instance properties, inherited ones included; an exact (case-sensitive) match wins over a case-insensitive one, and for a property hidden with `new` the most-derived one is used

### Performance Optimization

- **Expression Caching**: Automatically cache the generated expression trees (per type, parameter name and resolved property)
- **Reuse**: Efficiently reuse expressions for the same property across multiple calls
- **Minimal Overhead**: Reflection runs once per cached expression; compile the expression once and keep the delegate

### Error Handling

- **Validation**: Thorough validation of parameter and property names
- **Descriptive Errors**: Clear error messages for troubleshooting
- **Null Safety**: Proper handling of null inputs


## Usage Examples

### Basic Property Expression Creation

```csharp
// Create a property expression for accessing the Name property on a Person object
var expression = YANExpression.PropertyExpression<Person>("p", "Name");

// Compile and use the expression
var func = expression.Compile();
var person = new Person { Name = "John", Age = 30 };
string name = (string)func(person); // Returns "John"

// Create an expression for a numeric property
var ageExpression = YANExpression.PropertyExpression<Person>("p", "Age");
var ageFunc = ageExpression.Compile();
int age = (int)ageFunc(person); // Returns 30
```

### Working with Different Property Types

```csharp
// Create expressions for various property types
var person = new Person
{
    Name = "Alice",
    Age = 25,
    IsActive = true,
    CreatedDate = new DateTime(2023, 1, 15)
};

// String property
var nameExpr = YANExpression.PropertyExpression<Person>("p", "Name");
var nameFunc = nameExpr.Compile();
string name = (string)nameFunc(person); // Returns "Alice"

// Integer property
var ageExpr = YANExpression.PropertyExpression<Person>("p", "Age");
var ageFunc = ageExpr.Compile();
int age = (int)ageFunc(person); // Returns 25

// Boolean property
var activeExpr = YANExpression.PropertyExpression<Person>("p", "IsActive");
var activeFunc = activeExpr.Compile();
bool isActive = (bool)activeFunc(person); // Returns true

// DateTime property
var dateExpr = YANExpression.PropertyExpression<Person>("p", "CreatedDate");
var dateFunc = dateExpr.Compile();
DateTime date = (DateTime)dateFunc(person); // Returns 2023-01-15
```

### Using Expressions with Collections

```csharp
// Create a list of people
var people = new List<Person>
{
    new Person { Name = "John", Age = 30 },
    new Person { Name = "Alice", Age = 25 },
    new Person { Name = "Bob", Age = 35 }
};

// Create a property expression for the Name property
var nameExpr = YANExpression.PropertyExpression<Person>("p", "Name");
var nameFunc = nameExpr.Compile();

// Use the expression with LINQ to extract all names
var names = people.Select(p => nameFunc(p)).Cast<string>().ToList();
// names contains ["John", "Alice", "Bob"]

// Create a property expression for the Age property
var ageExpr = YANExpression.PropertyExpression<Person>("p", "Age");
var ageFunc = ageExpr.Compile();

// Use the expression with LINQ to find people older than 30
var olderPeople = people.Where(p => (int)ageFunc(p) > 30).ToList();
// olderPeople contains the Person with Name="Bob", Age=35
```

### Advanced Usage Examples

```csharp
// Create a dynamic property accessor
public object GetPropertyValue<T>(T obj, string propertyName)
{
    var expr = YANExpression.PropertyExpression<T>("x", propertyName);
    var func = expr.Compile();

    return func(obj);
}

// Use the dynamic accessor
var person = new Person { Name = "John", Age = 30 };
string name = (string)GetPropertyValue(person, "Name"); // Returns "John"
int age = (int)GetPropertyValue(person, "Age"); // Returns 30

// Create a generic property setter using expressions
public void SetPropertyValue<T, TValue>(T obj, string propertyName, TValue value)
{
    // Note: This example shows how you might extend YANExpression
    // The current implementation only supports property getters
    var parameter = Expression.Parameter(typeof(T), "x");
    var property = Expression.Property(parameter, propertyName);
    var valueParameter = Expression.Parameter(typeof(TValue), "value");
    var convertedValue = Expression.Convert(valueParameter, property.Type);
    var assign = Expression.Assign(property, convertedValue);
    var lambda = Expression.Lambda<Action<T, TValue>>(assign, parameter, valueParameter);
    var setter = lambda.Compile();

    setter(obj, value);
}

// Use the property setter
var anotherPerson = new Person();

SetPropertyValue(anotherPerson, "Name", "Alice");
SetPropertyValue(anotherPerson, "Age", 25);
// anotherPerson now has Name="Alice" and Age=25
```

### Error Handling Examples

```csharp
// Handle invalid parameter name
try
{
    var expr = YANExpression.PropertyExpression<Person>("", "Name");
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message); // "Parameter name cannot be null or whitespace."
}

// Handle invalid property name
try
{
    var expr = YANExpression.PropertyExpression<Person>("p", "");
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message); // "Property name cannot be null or whitespace."
}

// Handle non-existent property
try
{
    var expr = YANExpression.PropertyExpression<Person>("p", "Address");
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message); // "Type Person does not contain a property named 'Address'."
}
```

### Caching Demonstration

```csharp
// Demonstrate expression caching
var expr1 = YANExpression.PropertyExpression<Person>("p", "Name");
var expr2 = YANExpression.PropertyExpression<Person>("p", "Name");
var expr3 = YANExpression.PropertyExpression<Person>("x", "Name");

// expr1 and expr2 reference the same cached expression
bool areSameInstance = object.ReferenceEquals(expr1, expr2); // Returns true

// expr3 uses a different parameter name, so it's a different expression
bool areDifferentInstances = object.ReferenceEquals(expr1, expr3); // Returns false

// Different types with the same property name use different expressions
var customerExpr = YANExpression.PropertyExpression<Customer>("p", "Name");
bool areDifferentTypes = object.ReferenceEquals(expr1, customerExpr); // Returns false
```


## Changes in 9.0.0

- Properties only: a name that matches no property throws `ArgumentException`. 8.4 built a call for a name that matched a public parameterless method (`PropertyExpression<Foo>("x", "GetType")` was `x => x.GetType()`); 8.3.3 built a broken constant `System.Reflection.RuntimeMethodInfo` expression for it.
- The cache is keyed by the parameter name and the property the name resolves to, not by the raw name: `"Name"`, `"name"` and `"NAME"` return the same instance, and the case variants of a name no longer add cache entries.

## Changes since 8.3.3

- The cache key includes the parameter name: `("x", "Name")` followed by `("u", "Name")` returns `u => u.Name` (it returned the cached `x => x.Name`). Concurrent first calls for the same key return the same instance.
- Properties hidden with `new` and properties whose names differ only in case no longer throw `AmbiguousMatchException`: the most-derived property and the exact-case match win. The indexer `Item` is not treated as a property.
- The cache holds its types weakly (a `ConditionalWeakTable` keyed by type): calling `PropertyExpression<T>` with a type of a collectible `AssemblyLoadContext` (a plugin) no longer keeps that context from unloading, and the type's cached expressions go with it.


## Performance Considerations

- **Expression Caching**: The library caches expression trees by type, parameter name and resolved property, so repeated calls skip building the tree and return the same instance (the name is still matched against the type's cached property list on every call)
- **Compilation Cost**: The cache holds expression trees, not compiled delegates; `Compile()` is relatively expensive and runs on every call to it, so compile once and keep the delegate
- **Memory Usage**: Cached expressions are kept per type in a `ConditionalWeakTable`, which holds the type weakly, so the expressions of a type of a collectible `AssemblyLoadContext` are released when it unloads; for any other type they stay for the life of the process. Within a type the cache (a `ConcurrentDictionary`) is never trimmed, but it holds at most one entry per property and parameter name: spellings of a property that differ only in case share an entry, and a name that matches nothing throws and is not cached
- **Thread Safety**: The caching mechanism is thread-safe (`ConditionalWeakTable.GetValue`, then `ConcurrentDictionary.GetOrAdd`): concurrent first calls for the same key all receive the same instance
- **Debugging Support**: The thin public facade is marked `DebuggerHidden` and `DebuggerStepThrough`, so the debugger steps from your code straight into the implementation (`YANLib.Implementation`), whose code you can step through


## Implementation Details

- **Expression Trees**: Uses the Expression API from `System.Linq.Expressions` to build property access expressions
- **Caching Strategy**: Uses a `ConditionalWeakTable<Type, ConcurrentDictionary<(string ParameterName, PropertyInfo Property), LambdaExpression>>` for thread-safe caching that holds the types weakly
- **Value Type Handling**: Automatically converts value types to `object` using `Expression.Convert`
- **Reflection**: Resolves the name against the type's cached property list on every call, and builds the expression only on a cache miss
- **Error Handling**: Provides detailed error messages for common issues like null/empty names or non-existent properties


## Expression Operations Coverage

The library provides focused coverage of expression operations:

| Category | Functions |
|----------|-----------|
| **Property Access** | PropertyExpression<T> |
| **Expression Caching** | Internal caching of expression trees (not compiled delegates) |
| **Type Conversion** | Automatic boxing/unboxing for value types |
| **Error Handling** | Validation for parameter and property names |


## Technical Details

- **Expression Building**: Uses `System.Linq.Expressions` to dynamically build property access expressions at runtime
- **Expression Caching**: Implements a thread-safe caching mechanism using `ConditionalWeakTable<Type, ConcurrentDictionary<(string ParameterName, PropertyInfo Property), LambdaExpression>>` to store and reuse expression trees
- **Cache Key Structure**: Uses the object type (held weakly), then a tuple of `(string, PropertyInfo)` combining the parameter name and the resolved property, as the cache key
- **Parameter Naming**: Supports custom parameter names in expressions (e.g., `p => p.PropertyName` vs `x => x.PropertyName`)
- **Type Handling**: Automatically handles boxing/unboxing for value types when converting to/from `object`
- **Property Validation**: Performs validation to ensure properties exist on the target type before building expressions
- **Reflection Usage**: Uses reflection only when an expression is first built; callers compile the expression tree into a delegate
- **Thread Safety**: All operations are thread-safe, allowing concurrent access from multiple threads
- **Memory Management**: Shares one expression tree per type/parameter name/resolved property combination; entries are never evicted
