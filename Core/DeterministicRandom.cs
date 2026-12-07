namespace TrafficSimulation.Core;

/// <summary>
/// Small, explicitly specified PRNG so sequences do not depend on
/// System.Random implementation changes between .NET versions.
/// </summary>
public sealed class DeterministicRandom
{
    private ulong state;

    public DeterministicRandom(ulong seed)
    {
        state = seed;
    }

    public ulong NextUInt64()
    {
        // SplitMix64: fixed algorithm with a fully specified sequence.
        state += 0x9E3779B97F4A7C15UL;
        ulong z = state;
        z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
        z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
        return z ^ (z >> 31);
    }

    public double NextDouble()
    {
        return (NextUInt64() >> 11) * (1.0 / 9007199254740992.0);
    }

    public static ulong DeriveSeed(long masterSeed, ulong stream)
    {
        var mixer = new DeterministicRandom(unchecked((ulong)masterSeed) ^ stream);
        return mixer.NextUInt64();
    }
}