using Verdant.Rules.Randomness;

namespace Verdant.Rules.Tests;

public class BirthRollTests
{
    [Theory]
    [InlineData(1, AffinityRoll.OnePrimary)]
    [InlineData(25, AffinityRoll.OnePrimary)]
    [InlineData(26, AffinityRoll.TwoPrimaryOrPure)]
    [InlineData(51, AffinityRoll.SecondaryAndParent)]
    [InlineData(76, AffinityRoll.Mutation)]
    [InlineData(96, AffinityRoll.Mutation)]
    [InlineData(97, AffinityRoll.Inert)]
    [InlineData(98, AffinityRoll.Inert)]
    [InlineData(99, AffinityRoll.Loathed)]
    [InlineData(100, AffinityRoll.Loved)]
    public void Affinity_table_matches_note_06(int roll, AffinityRoll expected) =>
        Assert.Equal(expected, BirthRolls.AffinityFor(roll));

    [Theory]
    [InlineData(40, 0)]
    [InlineData(41, 1)]
    [InlineData(90, 1)]
    [InlineData(91, 2)]
    public void Innate_technique_odds(int roll, int expected) => Assert.Equal(expected, BirthRolls.InnateTechniquesFor(roll));

    [Theory]
    [InlineData(50, BlessingTier.None)]
    [InlineData(51, BlessingTier.Insignificant)]
    [InlineData(71, BlessingTier.Potent)]
    [InlineData(91, BlessingTier.Exalted)]
    public void Blessing_tiers(int roll, BlessingTier expected) => Assert.Equal(expected, BirthRolls.BlessingFor(roll));

    [Fact]
    public void The_same_seed_gives_the_same_birth()
    {
        var a = BirthRolls.Roll(new SeededRandom(42));
        var b = BirthRolls.Roll(new SeededRandom(42));
        Assert.Equal(a.Rolls, b.Rolls);
        Assert.Equal(a.Affinity, b.Affinity);
    }

    [Fact]
    public void Only_inert_characters_roll_for_vessel()
    {
        var sawInert = false;
        for (var seed = 0; seed < 5000; seed++)
        {
            var birth = BirthRolls.Roll(new SeededRandom(seed));
            if (birth.Affinity == AffinityRoll.Inert)
            {
                sawInert = true;
                Assert.Equal(4, birth.Rolls.Count);
            }
            else
            {
                Assert.False(birth.IsVessel);
                Assert.Equal(3, birth.Rolls.Count);
            }
        }
        Assert.True(sawInert);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void Rolls_outside_d100_are_rejected(int roll) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BirthRolls.AffinityFor(roll));
}
