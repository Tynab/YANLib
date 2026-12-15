namespace YANLib.Implementation;

internal static partial class YANRandom
{
    // A materialized array, each element drawn once, sequentially (8.x: a lazy sequence, PLINQ for 1,000 or more elements).
    internal static T?[] GenerateRandomsImplement<T>(object? size = null)
    {
        var result = new T?[GetSize(size)];

        for (var i = 0; i < result.Length; i++)
        {
            result[i] = GenerateRandomImplement<T>();
        }

        return result;
    }
}
