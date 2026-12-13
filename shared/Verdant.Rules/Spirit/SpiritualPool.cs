namespace Verdant.Rules.Spirit;

public readonly record struct SpendResult(double Spent, double Shortfall, int StrainGained);

/// <summary>
/// The Pool and Strain meters for one character (note 01). Flow is per technique; see <see cref="Casting"/>.
/// </summary>
public sealed class SpiritualPool
{
    public SpiritualPool(int spirit, int spiritualControl = 0)
    {
        BaseMax = DerivedStats.MaxPool(spirit);
        SpiritualControl = spiritualControl;
        Current = BaseMax;
    }

    public int BaseMax { get; }
    public int SpiritualControl { get; }
    public double Current { get; private set; }
    public int Strain { get; private set; }

    public StrainEffects StrainEffects => StrainEffects.For(Strain);

    /// <summary>Halved from strain level 7.</summary>
    public int Max => StrainEffects.PoolMaxHalved ? BaseMax / 2 : BaseMax;

    /// <summary>
    /// Spends SP. If the pool runs dry it empties and you take 1 strain per 2 SP short.
    /// (The spirit control challenge for the first point below zero isn't modelled yet.)
    /// </summary>
    public SpendResult Spend(double sp)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(sp);
        var shortfall = Math.Max(0, sp - Current);
        var spent = sp - shortfall;
        Current -= spent;
        var strain = AddStrain((int)(shortfall / Tuning.SpShortPerStrain));
        return new SpendResult(spent, shortfall, strain);
    }

    /// <summary>
    /// Passive regeneration. In combat it only refills up to 25% of max (traits can raise the cap);
    /// out of combat it refills to full.
    /// </summary>
    public void Regenerate(double amount, bool inCombat, double combatCapFraction = Tuning.InCombatRegenCap)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        var cap = inCombat ? Max * combatCapFraction : Max;
        if (Current >= cap) return;
        Current = Math.Min(cap, Current + amount);
    }

    /// <summary>SP restored by landing hits or Sparks of Truth. Ignores the in-combat cap.</summary>
    public void Restore(double amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        Current = Math.Min(Max, Current + amount);
    }

    /// <summary>Adds strain after Spiritual Control's reduction. Returns the strain actually gained.</summary>
    public int AddStrain(int strain)
    {
        var gained = StrainEffects.Reduce(strain, SpiritualControl);
        Strain = Math.Min(Tuning.MaxStrain, Strain + gained);
        Current = Math.Min(Current, Max);
        return gained;
    }

    /// <summary>Removes strain: 1 per long recovery period, up to 2 per Spark of Truth.</summary>
    public void ClearStrain(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        Strain = Math.Max(0, Strain - amount);
    }
}
