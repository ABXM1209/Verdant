namespace Verdant.Rules.Randomness;

/// <summary>The elemental affinity roll (rulebook step 2, updated in note 06).</summary>
public enum AffinityRoll
{
    OnePrimary,         // 01–25
    TwoPrimaryOrPure,   // 26–50: Pure (+) for single-element ancestries
    SecondaryAndParent, // 51–75
    Mutation,           // 76–96
    Inert,              // 97–98
    Loathed,            // 99: Dark
    Loved,              // 100: all four
}

public enum BlessingTier
{
    None,
    Insignificant,
    Potent,
    Exalted,
}

/// <param name="Rolls">The raw d100 rolls, in order: affinity, innate techniques, blessing, then Vessel if Inert.</param>
public sealed record BirthResult(
    AffinityRoll Affinity,
    bool IsVessel,
    int InnateTechniques,
    BlessingTier Blessing,
    IReadOnlyList<int> Rolls);

/// <summary>The birth lottery's three d100 rolls (rulebook step 2, notes 04 and 06).</summary>
public static class BirthRolls
{
    public static AffinityRoll AffinityFor(int d100) => CheckD100(d100) switch
    {
        <= 25 => AffinityRoll.OnePrimary,
        <= 50 => AffinityRoll.TwoPrimaryOrPure,
        <= 75 => AffinityRoll.SecondaryAndParent,
        <= 96 => AffinityRoll.Mutation,
        <= 98 => AffinityRoll.Inert,
        99 => AffinityRoll.Loathed,
        _ => AffinityRoll.Loved,
    };

    public static int InnateTechniquesFor(int d100) => CheckD100(d100) switch
    {
        <= 40 => 0,
        <= 90 => 1,
        _ => 2,
    };

    public static BlessingTier BlessingFor(int d100) => CheckD100(d100) switch
    {
        <= 50 => BlessingTier.None,
        <= 70 => BlessingTier.Insignificant,
        <= 90 => BlessingTier.Potent,
        _ => BlessingTier.Exalted,
    };

    public static BirthResult Roll(IRandomSource random)
    {
        var rolls = new List<int> { Dice.D100(random), Dice.D100(random), Dice.D100(random) };
        var affinity = AffinityFor(rolls[0]);

        var isVessel = false;
        if (affinity == AffinityRoll.Inert)
        {
            var vesselRoll = Dice.D100(random);
            rolls.Add(vesselRoll);
            isVessel = vesselRoll <= Tuning.VesselChancePercent;
        }

        return new BirthResult(affinity, isVessel, InnateTechniquesFor(rolls[1]), BlessingFor(rolls[2]), rolls);
    }

    private static int CheckD100(int d100) =>
        d100 is < 1 or > 100 ? throw new ArgumentOutOfRangeException(nameof(d100), d100, "A d100 roll is 1–100.") : d100;
}
