namespace Verdant.Rules.Randomness;

public interface IRandomSource
{
    /// <summary>A random integer in [<paramref name="minInclusive"/>, <paramref name="maxExclusive"/>).</summary>
    int Next(int minInclusive, int maxExclusive);
}

/// <summary>Repeatable randomness: the same seed always gives the same rolls.</summary>
public sealed class SeededRandom(int seed) : IRandomSource
{
    private readonly Random _random = new(seed);

    public int Next(int minInclusive, int maxExclusive) => _random.Next(minInclusive, maxExclusive);
}

public static class Dice
{
    public static int D100(IRandomSource random) => random.Next(1, 101);
    public static int D6(IRandomSource random) => random.Next(1, 7);
}
