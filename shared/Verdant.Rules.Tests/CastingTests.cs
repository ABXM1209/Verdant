using Verdant.Rules.Spirit;

namespace Verdant.Rules.Tests;

public class CastingTests
{
    [Fact]
    public void Worked_example_from_note_01()
    {
        // Pool 50 SP, Emission level 2 (efficiency 1.25, Flow 3), Spiritual Control 0.
        var pool = new SpiritualPool(spirit: 5);
        Assert.Equal(50, pool.Max);

        pool.Spend(5);
        var power = Mastery.PowerFromSp(5, level: 2);
        Assert.Equal(45, pool.Current);
        Assert.Equal(6, power);

        var flow = Casting.AvailableFlow(Mastery.EffectiveFlow(2, spiritualControl: 0), upkeepPerSecond: 0);

        var charged = Casting.Time(power, flow);
        Assert.Equal(2, charged.ChargeSeconds);
        Assert.Equal(0, charged.OverloadStrain);

        var overloaded = Casting.Time(power, flow, overload: true);
        Assert.Equal(0, overloaded.ChargeSeconds);
        Assert.Equal(1, overloaded.OverloadStrain);
        Assert.True(overloaded.Overloaded);
    }

    [Fact]
    public void Casts_within_flow_are_instant_and_free_of_strain()
    {
        var timing = Casting.Time(3, 3, overload: true);
        Assert.Equal(0, timing.ChargeSeconds);
        Assert.Equal(0, timing.OverloadStrain);
        Assert.False(timing.Overloaded);
    }

    [Fact]
    public void Upkeep_shares_the_flow()
    {
        // Holding Reinforcement at 2 ⚡/s with Flow 3 leaves 1 ⚡/s.
        Assert.Equal(1, Casting.AvailableFlow(3, 2));
        Assert.Equal(0, Casting.AvailableFlow(3, 5));
        Assert.Equal(4, Casting.Time(4, Casting.AvailableFlow(3, 2)).ChargeSeconds);
    }

    [Fact]
    public void Any_overload_costs_at_least_one_strain() =>
        Assert.Equal(1, Casting.Time(4, 3, overload: true).OverloadStrain);

    [Fact]
    public void No_flow_left_means_it_cannot_charge() =>
        Assert.Equal(double.PositiveInfinity, Casting.Time(2, 0).ChargeSeconds);
}
