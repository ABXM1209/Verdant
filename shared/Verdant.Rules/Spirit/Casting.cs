namespace Verdant.Rules.Spirit;

public readonly record struct CastTiming(double ChargeSeconds, int OverloadStrain, bool Overloaded);

/// <summary>Flow as a rate (note 01): charge time, Overload and shared upkeep.</summary>
public static class Casting
{
    /// <summary>Flow left after upkeep for ongoing Aura, Barrier, Summons and held Shift mass.</summary>
    public static double AvailableFlow(int effectiveFlow, double upkeepPerSecond) =>
        Math.Max(0, effectiveFlow - Math.Max(0, upkeepPerSecond));

    /// <summary>
    /// A cast at or below the available Flow fires instantly. A bigger one charges for (cost ÷ Flow) seconds,
    /// or, when overloaded, fires instantly and costs 1 strain per Flow's worth of excess, rounded up.
    /// </summary>
    public static CastTiming Time(double flowPower, double availableFlow, bool overload = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(flowPower);
        if (flowPower <= availableFlow) return new CastTiming(0, 0, false);

        if (overload)
        {
            var excess = flowPower - availableFlow;
            var strain = (int)Math.Ceiling(excess / Math.Max(1, availableFlow) - 1e-9);
            return new CastTiming(0, strain, true);
        }

        var seconds = availableFlow <= 0 ? double.PositiveInfinity : flowPower / availableFlow;
        return new CastTiming(seconds, 0, false);
    }
}
