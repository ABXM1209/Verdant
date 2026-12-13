using Verdant.Rules.Techniques;

namespace Verdant.Rules.Spirit;

/// <summary>Per-level tables shared by every learnable and innate technique (notes 01, 03, 05).</summary>
public static class Mastery
{
    public const int MinLevel = 1;
    public const int MaxLevel = 5;

    /// <summary>⚡ bought per SP spent.</summary>
    public static double Efficiency(int level) => Tuning.EfficiencyByLevel[Index(level)];

    /// <summary>⚡ per second the technique can push out, before Spiritual Control.</summary>
    public static int Flow(int level) => Tuning.FlowByLevel[Index(level)];

    /// <summary>Spiritual Control adds to Flow for every technique (note 01).</summary>
    public static int EffectiveFlow(int level, int spiritualControl) => Flow(level) + Math.Max(0, spiritualControl);

    /// <summary>Shift moves up to Flow² blocks (1 block = 1 tile), capped at 100 at level 5.</summary>
    public static int ShiftCapacity(int level) => Flow(level) * Flow(level);

    /// <summary>
    /// How many components one technique can hold (note 02): direct deliveries hold 1/1/2/2/3,
    /// and Inscription holds up to its Flow.
    /// </summary>
    public static int ComponentLimit(Delivery delivery, int level)
    {
        Index(level);
        return delivery == Delivery.Inscription
            ? Flow(level)
            : level switch { 1 or 2 => 1, 3 or 4 => 2, _ => 3 };
    }

    /// <summary>Insight needed to raise a technique to <paramref name="targetLevel"/> (note 05).</summary>
    public static int InsightToReach(int targetLevel) => Tuning.InsightToReachLevel[Index(targetLevel)];

    /// <summary>⚡ bought with <paramref name="sp"/> SP at this level, rounded down.</summary>
    public static int PowerFromSp(int sp, int level) => (int)Math.Floor(sp * Efficiency(level) + 1e-9);

    /// <summary>SP needed to pay for <paramref name="power"/> ⚡ at this level, rounded up.</summary>
    public static int SpForPower(double power, int level) =>
        power <= 0 ? 0 : (int)Math.Ceiling(power / Efficiency(level) - 1e-9);

    private static int Index(int level) =>
        level is < MinLevel or > MaxLevel
            ? throw new ArgumentOutOfRangeException(nameof(level), level, $"Levels run {MinLevel}–{MaxLevel}.")
            : level - 1;
}
