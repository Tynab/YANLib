using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using static System.Linq.Expressions.Expression;

namespace YANLib.Implementation;

internal static partial class YANExpression
{
    /// <summary>
    /// The expressions built so far, per type, then per parameter name and resolved property. The types are held weakly (a <see cref="ConditionalWeakTable{TKey, TValue}"/>),
    /// so a type of a collectible <c>AssemblyLoadContext</c> does not keep it from unloading. The key is the property that the name resolves to, not the name
    /// itself, so the spellings of one property that differ only in case share one entry, and a type has at most one entry per property and parameter name.
    /// A name that matches no property throws and is not cached.
    /// </summary>
    private static readonly ConditionalWeakTable<Type, ConcurrentDictionary<(string ParameterName, PropertyInfo Property), LambdaExpression>> Cache = new();

    internal static Expression<Func<T, object>> PropertyExpressionImplement<T>(string parameterName, string propertyName)
    {
        if (parameterName.IsNullWhiteSpaceImplement())
        {
            throw new ArgumentException("Parameter name cannot be null or whitespace.", nameof(parameterName));
        }

        if (propertyName.IsNullWhiteSpaceImplement())
        {
            throw new ArgumentException("Property name cannot be null or whitespace.", nameof(propertyName));
        }

        var property = typeof(T).GetPropertyImplement(propertyName)
            ?? throw new ArgumentException($"Type {typeof(T).Name} does not contain a property named '{propertyName}'.", nameof(propertyName));

        return (Expression<Func<T, object>>)Cache.GetValue(typeof(T), static _ => new())
            .GetOrAdd((parameterName, property), static key => CreatePropertyExpression<T>(key.ParameterName, key.Property));
    }

    private static Expression<Func<T, object>> CreatePropertyExpression<T>(string parameterName, PropertyInfo property)
    {
        var parameter = Parameter(typeof(T), parameterName);
        Expression body = Property(parameter, property);

        if (body.Type.IsValueType)
        {
            body = Convert(body, typeof(object));
        }

        return Lambda<Func<T, object>>(body, parameter);
    }
}
