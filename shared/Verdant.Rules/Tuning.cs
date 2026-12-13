namespace Verdant.Rules;

/// <summary>
/// Every starting number from the design notes, in one place so the simulator (M2) can tune them.
/// Values marked PLACEHOLDER aren't set by any note yet.
/// </summary>
public static class Tuning
{
    // Attributes (rulebook, note 01)
    public const int HealthPerDurability = 5;
    public const int PoolPerSpirit = 10;

    // Pool regeneration (note 01)
    public const double InCombatRegenCap = 0.25;

    // Strain (note 01, Circuit Strain)
    public const int MaxStrain = 9;
    public const int SpShortPerStrain = 2;

    /// <summary>PLACEHOLDER: every N points of Spiritual Control removes 1 strain from each gain (never below 1).</summary>
    public const int SpiritualControlPerStrainReduced = 3;

    // Level tables (notes 01, 03, 05). Index 0 is level 1.
    public static IReadOnlyList<double> EfficiencyByLevel { get; } = [1.0, 1.25, 1.5, 1.75, 2.0];
    public static IReadOnlyList<int> FlowByLevel { get; } = [2, 3, 5, 7, 10];

    /// <summary>Insight needed to reach each level. Level 1 is free.</summary>
    public static IReadOnlyList<int> InsightToReachLevel { get; } = [0, 3, 5, 8, 13];

    // Technique pricing (notes 01, 02)
    public const double ComponentBasePower = 1.0; // PLACEHOLDER for Charm, Illusion, Revelation, Transmutation, Translocation
    public const double InscriptionPowerPerComponent = 3.0;
    public const int BarrierHpPerPower = 4;
    public const double SynergyDiscount = 1.0;
    public const double MinimumTechniquePower = 1.0;
    public const double MediumRangeMultiplier = 1.25;
    public const double LongRangeMultiplier = 1.5;
    public const double SmallAreaMultiplier = 1.5;
    public const double LargeAreaMultiplier = 2.5;
    public const double HomingPower = 1.0;
    public const double SpeedPower = 1.0;

    /// <summary>PLACEHOLDER: upkeep per second for a sustained technique, as a fraction of its cost.</summary>
    public const double SustainedUpkeepRate = 0.2;

    // Elements (note 06)
    /// <summary>PLACEHOLDER: Dark and the world deal this much extra damage to each other.</summary>
    public const double DarkWorldMultiplier = 1.5;

    // Birth lottery (note 06)
    /// <summary>PLACEHOLDER: the chance out of 100 that an Inert character rolls Vessel.</summary>
    public const int VesselChancePercent = 50;
}
