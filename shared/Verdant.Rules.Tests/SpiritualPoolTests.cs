using Verdant.Rules.Spirit;

namespace Verdant.Rules.Tests;

public class SpiritualPoolTests
{
    [Fact]
    public void Pool_max_is_spirit_times_ten()
    {
        Assert.Equal(30, new SpiritualPool(spirit: 3).Max);
        Assert.Equal(30, new Attributes(1, 1, 1, 3).MaxPool);
        Assert.Equal(15, new Attributes(1, 1, 3, 1).MaxHealth);
    }

    [Fact]
    public void Greg_example_from_circuit_strain()
    {
        // Greg has 3 SP left and uses a technique costing 7: 4 SP short, so 2 strain and an empty pool.
        var pool = new SpiritualPool(spirit: 1);
        pool.Spend(7);
        Assert.Equal(3, pool.Current);

        var result = pool.Spend(7);

        Assert.Equal(0, pool.Current);
        Assert.Equal(4, result.Shortfall);
        Assert.Equal(2, result.StrainGained);
        Assert.Equal(2, pool.Strain);
    }

    [Fact]
    public void In_combat_regeneration_stops_at_a_quarter()
    {
        var pool = new SpiritualPool(spirit: 4); // max 40, cap 10
        pool.Spend(40);

        pool.Regenerate(25, inCombat: true);
        Assert.Equal(10, pool.Current);

        pool.Regenerate(5, inCombat: true);
        Assert.Equal(10, pool.Current);
    }

    [Fact]
    public void Traits_can_raise_the_in_combat_cap()
    {
        var pool = new SpiritualPool(spirit: 4);
        pool.Spend(40);
        pool.Regenerate(100, inCombat: true, combatCapFraction: 0.5);
        Assert.Equal(20, pool.Current);
    }

    [Fact]
    public void Out_of_combat_regeneration_refills_to_full()
    {
        var pool = new SpiritualPool(spirit: 4);
        pool.Spend(40);
        pool.Regenerate(100, inCombat: false);
        Assert.Equal(40, pool.Current);
    }

    [Fact]
    public void Hits_and_sparks_restore_past_the_combat_cap()
    {
        var pool = new SpiritualPool(spirit: 4);
        pool.Spend(40);
        pool.Regenerate(10, inCombat: true);
        pool.Restore(15);
        Assert.Equal(25, pool.Current);
    }

    [Fact]
    public void Strain_seven_halves_the_pool()
    {
        var pool = new SpiritualPool(spirit: 4);
        pool.AddStrain(7);
        Assert.Equal(20, pool.Max);
        Assert.Equal(20, pool.Current);
        Assert.True(pool.StrainEffects.PoolMaxHalved);
        Assert.False(pool.StrainEffects.InnateBurntOut);
    }

    [Fact]
    public void Strain_caps_at_nine_and_clears()
    {
        var pool = new SpiritualPool(spirit: 2);
        pool.AddStrain(20);
        Assert.Equal(9, pool.Strain);
        Assert.True(pool.StrainEffects.SoulShattered);

        pool.ClearStrain(2);
        Assert.Equal(7, pool.Strain);
    }

    [Theory]
    [InlineData(1, 1, 0)]
    [InlineData(2, 2, 0)]
    [InlineData(3, 3, 3)]
    [InlineData(6, 6, 6)]
    public void Strain_penalties(int level, int controlPenalty, int challengePenalty)
    {
        var effects = StrainEffects.For(level);
        Assert.Equal(controlPenalty, effects.SpiritualControlPenalty);
        Assert.Equal(challengePenalty, effects.SpiritualChallengePenalty);
    }

    [Theory]
    [InlineData(3, 0, 3)]
    [InlineData(3, 3, 2)]
    [InlineData(3, 9, 1)]
    [InlineData(1, 9, 1)]
    [InlineData(0, 9, 0)]
    public void Spiritual_control_reduces_strain_but_never_below_one(int strain, int control, int expected) =>
        Assert.Equal(expected, StrainEffects.Reduce(strain, control));
}
