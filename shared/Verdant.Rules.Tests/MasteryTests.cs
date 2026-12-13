using Verdant.Rules.Spirit;
using Verdant.Rules.Techniques;

namespace Verdant.Rules.Tests;

public class MasteryTests
{
    [Theory]
    [InlineData(1, 1.0, 2, 4)]
    [InlineData(2, 1.25, 3, 9)]
    [InlineData(3, 1.5, 5, 25)]
    [InlineData(4, 1.75, 7, 49)]
    [InlineData(5, 2.0, 10, 100)]
    public void Level_tables_match_note_01(int level, double efficiency, int flow, int shiftBlocks)
    {
        Assert.Equal(efficiency, Mastery.Efficiency(level));
        Assert.Equal(flow, Mastery.Flow(level));
        Assert.Equal(shiftBlocks, Mastery.ShiftCapacity(level));
    }

    [Fact]
    public void Spiritual_control_adds_to_flow() => Assert.Equal(5, Mastery.EffectiveFlow(2, 2));

    [Theory]
    [InlineData(Delivery.Emission, new[] { 1, 1, 2, 2, 3 })]
    [InlineData(Delivery.Barrier, new[] { 1, 1, 2, 2, 3 })]
    [InlineData(Delivery.Inscription, new[] { 2, 3, 5, 7, 10 })]
    public void Component_limits_match_note_02(Delivery delivery, int[] limits)
    {
        for (var level = 1; level <= 5; level++)
            Assert.Equal(limits[level - 1], Mastery.ComponentLimit(delivery, level));
    }

    [Theory]
    [InlineData(2, 3)]
    [InlineData(3, 5)]
    [InlineData(4, 8)]
    [InlineData(5, 13)]
    public void Insight_costs_match_note_05(int level, int insight) => Assert.Equal(insight, Mastery.InsightToReach(level));

    [Fact]
    public void Five_sp_at_level_2_buys_six_power() => Assert.Equal(6, Mastery.PowerFromSp(5, 2));

    [Theory]
    [InlineData(6, 2, 5)]
    [InlineData(1.875, 1, 2)]
    [InlineData(0, 3, 0)]
    public void Sp_for_power_rounds_up(double power, int level, int sp) => Assert.Equal(sp, Mastery.SpForPower(power, level));

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Levels_outside_1_to_5_are_rejected(int level) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Mastery.Flow(level));
}
