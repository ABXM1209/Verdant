namespace Verdant.Rules.Spirit;

/// <summary>
/// What a circuit strain level does (Rulebook (1), Circuit Strain). You suffer your current level and everything below it.
/// </summary>
public readonly record struct StrainEffects(
    int Level,
    int SpiritualControlPenalty,
    int SpiritualChallengePenalty,
    bool PoolMaxHalved,
    bool InnateBurntOut,
    bool SoulShattered)
{
    public static StrainEffects For(int level)
    {
        level = Math.Clamp(level, 0, Tuning.MaxStrain);
        return new StrainEffects(
            Level: level,
            SpiritualControlPenalty: level,
            SpiritualChallengePenalty: level >= 3 ? level : 0,
            PoolMaxHalved: level >= 7,
            InnateBurntOut: level >= 8,
            SoulShattered: level >= 9);
    }

    /// <summary>Spiritual Control reduces each strain gain (note 01), but never below 1 when there was any.</summary>
    public static int Reduce(int strain, int spiritualControl)
    {
        if (strain <= 0) return 0;
        var reduction = Math.Max(0, spiritualControl) / Tuning.SpiritualControlPerStrainReduced;
        return Math.Max(1, strain - reduction);
    }
}
