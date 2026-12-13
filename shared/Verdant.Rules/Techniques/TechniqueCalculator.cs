using Verdant.Rules.Spirit;

namespace Verdant.Rules.Techniques;

/// <param name="Power">Total ⚡ after modifiers, synergy and restrictions.</param>
/// <param name="PoolPower">⚡ drawn from the Pool. Zero for Shift, which pays in Flow only.</param>
/// <param name="FlowPower">⚡ pushed through Flow, which sets charge time.</param>
/// <param name="SpCost">SP to pay for <paramref name="PoolPower"/> at the caster's level.</param>
public sealed record TechniqueCost(
    double Power,
    double PoolPower,
    double FlowPower,
    double UpkeepPerSecond,
    int SpCost,
    IReadOnlyList<Component> SynergyComponents);

/// <summary>Prices and validates techniques built from the grammar (notes 01, 02).</summary>
public static class TechniqueCalculator
{
    private static readonly HashSet<Component> LockedComponents = [Component.Rejuvenative, Component.Soulcraft];

    /// <summary>Returns the reasons a technique can't be used by this caster; an empty list means it's valid.</summary>
    public static IReadOnlyList<string> Validate(Technique technique, CasterProfile caster)
    {
        var errors = new List<string>();

        var limit = Mastery.ComponentLimit(technique.Delivery, caster.DeliveryLevel);
        if (technique.Components.Count == 0)
            errors.Add("A technique needs at least one component.");
        if (technique.Components.Count > limit)
            errors.Add($"{technique.Delivery} at level {caster.DeliveryLevel} holds {limit} component(s), not {technique.Components.Count}.");

        foreach (var use in technique.Components)
        {
            if (use.Magnitude < 1)
                errors.Add($"{use.Component} needs a magnitude of at least 1.");
            if (LockedComponents.Contains(use.Component) && caster.UnlockedComponents?.Contains(use.Component) != true)
                errors.Add($"{use.Component} is locked. It's unlocked by background or story events.");
        }

        if (technique.Count < 1)
            errors.Add("Count must be at least 1.");
        if (technique.Source.Kind == SourceKind.Element && technique.Source.Element is null)
            errors.Add("An elemental source needs an element.");
        if (technique.Source.Kind == SourceKind.Innate && string.IsNullOrWhiteSpace(technique.Source.InnateId))
            errors.Add("An innate source needs an innate technique id.");

        return errors;
    }

    /// <summary>
    /// Cost = (sum of components × range × area × count) + flat modifiers − synergy − restrictions, minimum 1 ⚡.
    /// </summary>
    /// <param name="takeSynergyDiscount">Synergy gives −1 ⚡ or a boost. False means the caster chose the boost.</param>
    public static TechniqueCost Cost(Technique technique, CasterProfile caster, bool takeSynergyDiscount = true)
    {
        var perComponent = technique.Delivery == Delivery.Inscription
            ? Tuning.InscriptionPowerPerComponent
            : Tuning.ComponentBasePower;

        var power = technique.Components.Sum(c => perComponent * c.Magnitude)
                    * RangeMultiplier(technique.Range)
                    * AreaMultiplier(technique.Area)
                    * Math.Max(1, technique.Count);

        if (technique.Homing) power += Tuning.HomingPower;
        if (technique.Fast) power += Tuning.SpeedPower;

        var synergy = technique.Components
            .Select(c => c.Component)
            .Where(c => HasSynergy(c, technique, caster))
            .ToList();

        if (takeSynergyDiscount) power -= synergy.Count * Tuning.SynergyDiscount;
        power -= technique.Restrictions?.Sum(r => r.PowerDiscount) ?? 0;
        power = Math.Max(Tuning.MinimumTechniquePower, power);

        var poolPower = technique.Delivery == Delivery.Shift ? 0 : power;
        var upkeep = technique.Duration == Duration.Sustained ? power * Tuning.SustainedUpkeepRate : 0;

        return new TechniqueCost(
            Power: power,
            PoolPower: poolPower,
            FlowPower: power,
            UpkeepPerSecond: upkeep,
            SpCost: Mastery.SpForPower(poolPower, caster.DeliveryLevel),
            SynergyComponents: synergy);
    }

    /// <summary>
    /// A component has synergy when the caster has what enhances it: Emissive with Emission, Abjurative with Barrier,
    /// Soulcraft with Summoning, Elemental with an elemental affinity (Inscription Components 2.0).
    /// </summary>
    public static bool HasSynergy(Component component, Technique technique, CasterProfile caster)
    {
        bool Knows(Delivery d) => technique.Delivery == d || caster.KnownDeliveries?.Contains(d) == true;

        return component switch
        {
            Component.Emissive => Knows(Delivery.Emission),
            Component.Abjurative => Knows(Delivery.Barrier),
            Component.Soulcraft => Knows(Delivery.Summoning),
            Component.Elemental => caster.HasElementalAffinity,
            _ => false,
        };
    }

    public static double RangeMultiplier(RangeModifier range) => range switch
    {
        RangeModifier.Short => 1.0,
        RangeModifier.Medium => Tuning.MediumRangeMultiplier,
        RangeModifier.Long => Tuning.LongRangeMultiplier,
        _ => throw new ArgumentOutOfRangeException(nameof(range)),
    };

    public static double AreaMultiplier(AreaModifier area) => area switch
    {
        AreaModifier.Single => 1.0,
        AreaModifier.Small => Tuning.SmallAreaMultiplier,
        AreaModifier.Large => Tuning.LargeAreaMultiplier,
        _ => throw new ArgumentOutOfRangeException(nameof(area)),
    };
}
