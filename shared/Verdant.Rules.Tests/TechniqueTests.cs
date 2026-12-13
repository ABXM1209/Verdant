using Verdant.Rules.Elements;
using Verdant.Rules.Techniques;

namespace Verdant.Rules.Tests;

public class TechniqueTests
{
    private static Technique Fireball => new(
        "Fireball",
        TechniqueSource.Of(Element.Fire),
        Delivery.Emission,
        [new ComponentUse(Component.Emissive)],
        Range: RangeModifier.Medium,
        Area: AreaModifier.Small);

    [Fact]
    public void Fireball_from_note_02_costs_about_two_power()
    {
        var caster = new CasterProfile(DeliveryLevel: 1);

        var cost = TechniqueCalculator.Cost(Fireball, caster, takeSynergyDiscount: false);

        Assert.Equal(1.875, cost.Power);
        Assert.Equal(2, cost.SpCost);
        Assert.Equal([Component.Emissive], cost.SynergyComponents);
    }

    [Fact]
    public void Taking_the_synergy_discount_never_goes_below_one()
    {
        var cost = TechniqueCalculator.Cost(Fireball, new CasterProfile(DeliveryLevel: 1));
        Assert.Equal(1, cost.Power);
    }

    [Fact]
    public void Potency_count_and_flat_modifiers_stack()
    {
        // Three potency-2 homing bolts: 2 × 3 = 6, +1 homing, −1 Emission synergy = 6.
        var volley = new Technique("Volley", TechniqueSource.Raw, Delivery.Emission,
            [new ComponentUse(Component.Emissive, Magnitude: 2)], Count: 3, Homing: true);

        Assert.Equal(6, TechniqueCalculator.Cost(volley, new CasterProfile(DeliveryLevel: 2)).Power);
    }

    [Fact]
    public void Inscription_costs_three_per_component()
    {
        var ward = new Technique("Ward", TechniqueSource.Raw, Delivery.Inscription,
            [new ComponentUse(Component.Abjurative), new ComponentUse(Component.Revelation)]);

        var cost = TechniqueCalculator.Cost(ward, new CasterProfile(DeliveryLevel: 1), takeSynergyDiscount: false);

        Assert.Equal(6, cost.Power);
        Assert.Empty(cost.SynergyComponents);
    }

    [Fact]
    public void Synergy_comes_from_other_known_deliveries_and_affinity()
    {
        var ward = new Technique("Ward", TechniqueSource.Raw, Delivery.Inscription,
            [new ComponentUse(Component.Abjurative), new ComponentUse(Component.Elemental)]);
        var caster = new CasterProfile(1, KnownDeliveries: new HashSet<Delivery> { Delivery.Barrier }, HasElementalAffinity: true);

        var cost = TechniqueCalculator.Cost(ward, caster);

        Assert.Equal(4, cost.Power);
        Assert.Equal([Component.Abjurative, Component.Elemental], cost.SynergyComponents);
    }

    [Fact]
    public void Shift_pays_in_flow_only()
    {
        var lash = new Technique("Water Lash", TechniqueSource.Of(Element.Water), Delivery.Shift,
            [new ComponentUse(Component.Elemental, Magnitude: 4)]);

        var cost = TechniqueCalculator.Cost(lash, new CasterProfile(2), takeSynergyDiscount: false);

        Assert.Equal(0, cost.PoolPower);
        Assert.Equal(4, cost.FlowPower);
        Assert.Equal(0, cost.SpCost);
    }

    [Fact]
    public void Restrictions_lower_the_cost()
    {
        var vow = Fireball with { Restrictions = [new Restriction("Only while standing still", 0.5)] };
        var cost = TechniqueCalculator.Cost(vow, new CasterProfile(1), takeSynergyDiscount: false);
        Assert.Equal(1.375, cost.Power);
    }

    [Fact]
    public void Sustained_techniques_have_upkeep()
    {
        var dome = new Technique("Dome", TechniqueSource.Raw, Delivery.Barrier,
            [new ComponentUse(Component.Abjurative, Magnitude: 5)], Duration: Duration.Sustained);

        var cost = TechniqueCalculator.Cost(dome, new CasterProfile(1), takeSynergyDiscount: false);

        Assert.Equal(5, cost.Power);
        Assert.Equal(1, cost.UpkeepPerSecond, precision: 6);
    }

    [Fact]
    public void Too_many_components_for_the_level_is_invalid()
    {
        var knockback = new Technique("Knockback Bolt", TechniqueSource.Raw, Delivery.Emission,
            [new ComponentUse(Component.Emissive), new ComponentUse(Component.Translocation)]);

        Assert.NotEmpty(TechniqueCalculator.Validate(knockback, new CasterProfile(2)));
        Assert.Empty(TechniqueCalculator.Validate(knockback, new CasterProfile(3)));
    }

    [Fact]
    public void Locked_components_need_unlocking()
    {
        var mend = new Technique("Mend", TechniqueSource.Raw, Delivery.Emission, [new ComponentUse(Component.Rejuvenative)]);

        Assert.NotEmpty(TechniqueCalculator.Validate(mend, new CasterProfile(1)));
        Assert.Empty(TechniqueCalculator.Validate(mend,
            new CasterProfile(1, UnlockedComponents: new HashSet<Component> { Component.Rejuvenative })));
    }

    [Fact]
    public void Sources_need_their_details()
    {
        var noElement = Fireball with { Source = new TechniqueSource(SourceKind.Element) };
        var noInnate = Fireball with { Source = new TechniqueSource(SourceKind.Innate) };

        Assert.NotEmpty(TechniqueCalculator.Validate(noElement, new CasterProfile(1)));
        Assert.NotEmpty(TechniqueCalculator.Validate(noInnate, new CasterProfile(1)));
        Assert.Empty(TechniqueCalculator.Validate(Fireball, new CasterProfile(1)));
    }
}
