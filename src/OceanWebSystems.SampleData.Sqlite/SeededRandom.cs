namespace OceanWebSystems.SampleData.Sqlite;

internal sealed class SeededRandom
{
    private ulong _state;

    public SeededRandom(int seed)
    {
        _state = unchecked((ulong)(long)seed);
    }

    private ulong NextUInt64()
    {
        _state += 0x9E3779B97F4A7C15UL;

        var value = _state;

        value = (value ^ (value >> 30)) * 0xBF58476D1CE4E5B9UL;
        value = (value ^ (value >> 27)) * 0x94D049BB133111EBUL;

        return value ^ (value >> 31);
    }

    public long NextInt64(long exclusiveMax)
    {
        if (exclusiveMax <= 0)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(exclusiveMax, nameof(exclusiveMax));
        }

        var bound = (ulong)exclusiveMax;
        var threshold = unchecked(0UL - bound) % bound;

        ulong value;

        do
        {
            value = NextUInt64();
        }
        while (value < threshold);

        return (long)(value % bound);
    }

    public void Shuffle<T>(IList<T> items)
    {
        for (var i = items.Count - 1; i > 0; i--)
        {
            var j = (int)NextInt64(i + 1);

            (items[i], items[j]) = (items[j], items[i]);
        }
    }
}
