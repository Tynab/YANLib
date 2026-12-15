
namespace YANLib.Implementation;

internal static partial class YANRandom
{
    // The input is read once: a list is indexed, any other sequence is copied first.
    internal static T GenerateRandomImplement<T>(this IEnumerable<object?>? input) where T : unmanaged
    {
        if (input is null)
        {
            return default;
        }

        var list = input as IList<object?> ?? [.. input];

        return list.Count is 0 ? default : list[Random.Shared.Next(list.Count)].ParseImplement<T>();
    }
}
