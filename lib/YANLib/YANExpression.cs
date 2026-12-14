using System.Diagnostics;
using System.Linq.Expressions;
using static YANLib.Implementation.YANExpression;

namespace YANLib;

/// <summary>
/// Provides extension methods for working with expressions.
/// </summary>
/// <remarks>
/// This class contains methods for creating and manipulating expressions,
/// which are useful for dynamic property access and reflection-based operations.
/// </remarks>
public static partial class YANExpression
{
    /// <summary>
    /// Creates a strongly-typed expression that accesses a property of type <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type containing the property to access.</typeparam>
    /// <param name="parameterName">The name of the parameter in the resulting lambda expression. Cannot be null or whitespace.</param>
    /// <param name="propertyName">The name of the property to access. Cannot be null or whitespace.</param>
    /// <returns>A lambda expression that accesses the specified property on an object of type <typeparamref name="T"/>.</returns>
    /// <remarks>
    /// This method creates an expression of the form: <c>x => x.PropertyName</c> where x is the parameter name.
    /// The property is looked up among the readable, non-indexer public instance properties of <typeparamref name="T"/>, inherited ones included:
    /// an exact (case-sensitive) match wins over a case-insensitive one, and for a property hidden with <c>new</c> the most-derived one is used.
    /// Only properties are resolved: a name that matches no property throws <see cref="ArgumentException"/>, even when <typeparamref name="T"/> has a method of that
    /// name (such as <c>ToString</c> or <c>GetType</c>), so no method is ever invoked by the resulting expression. Untrusted names (such as user-supplied sort fields)
    /// can still be checked with <see cref="YANObject.IsValidField{T}(string)"/> first.
    /// If the property is a value type, it will be automatically boxed to an object.
    /// The expression tree (not a compiled delegate) is cached per type, parameter name and resolved property, so repeated calls return the same instance, and
    /// names that differ only in case and resolve to the same property share one entry; <see cref="LambdaExpression.Compile()"/> is not cached. Within a type the
    /// cache holds at most one expression per property and parameter name (a name that matches nothing throws and is not cached); the type itself is held weakly,
    /// so the cached expressions of a type of a collectible <c>AssemblyLoadContext</c> are released when that context unloads.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="parameterName"/> or <paramref name="propertyName"/> is null or whitespace,
    /// or when no readable, non-indexer public instance property with the specified name exists on type <typeparamref name="T"/>.
    /// </exception>
    [DebuggerHidden]
    [DebuggerStepThrough]
    public static Expression<Func<T, object>> PropertyExpression<T>(string parameterName, string propertyName) => PropertyExpressionImplement<T>(parameterName, propertyName);
}
