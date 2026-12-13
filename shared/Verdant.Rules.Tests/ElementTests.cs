using Verdant.Rules.Elements;

namespace Verdant.Rules.Tests;

public class ElementTests
{
    [Theory]
    [InlineData(Element.Earth, Element.Fire, Element.Metal)]
    [InlineData(Element.Earth, Element.Water, Element.Flora)]
    [InlineData(Element.Earth, Element.Wind, Element.Sand)]
    [InlineData(Element.Fire, Element.Water, Element.Steam)]
    [InlineData(Element.Fire, Element.Wind, Element.Scorch)]
    [InlineData(Element.Water, Element.Wind, Element.Frost)]
    public void Pairs_make_their_lore_child_in_either_order(Element a, Element b, Element child)
    {
        Assert.Equal(child, ElementRules.Child(a, b));
        Assert.Equal(child, ElementRules.Child(b, a));
        var parents = ElementRules.Parents(child);
        Assert.NotNull(parents);
        Assert.Contains(a, new[] { parents.Value.Item1, parents.Value.Item2 });
    }

    [Fact]
    public void Two_axes_of_opposites()
    {
        Assert.Equal(ElementRelation.Opposite, ElementRules.Relation(Element.Fire, Element.Water));
        Assert.Equal(ElementRelation.Opposite, ElementRules.Relation(Element.Earth, Element.Wind));
        Assert.Equal(ElementRelation.Neighbour, ElementRules.Relation(Element.Fire, Element.Wind));
        Assert.Equal(ElementRelation.Neighbour, ElementRules.Relation(Element.Earth, Element.Water));
        Assert.Equal(ElementRelation.Unrelated, ElementRules.Relation(Element.Metal, Element.Water));
        Assert.Equal(ElementRelation.DarkVersusWorld, ElementRules.Relation(Element.Dark, Element.Frost));
    }

    [Fact]
    public void No_element_dominates()
    {
        var primaries = new[] { Element.Earth, Element.Fire, Element.Water, Element.Wind };
        foreach (var e in primaries)
            Assert.Single(primaries, other => ElementRules.Relation(e, other) == ElementRelation.Opposite);
    }

    [Fact]
    public void Opposites_clash_and_the_bigger_wins_with_the_difference()
    {
        var result = ElementRules.Clash(Element.Water, 5, Element.Fire, 3);

        Assert.Equal(Element.Water, result.Winner);
        Assert.Equal(2, result.WinnerRemaining);
        Assert.Equal(Element.Steam, result.Child);
        Assert.Equal(3, result.ChildMagnitude);
        Assert.False(result.BothContinue);
    }

    [Fact]
    public void Equal_opposites_cancel_into_their_child()
    {
        var result = ElementRules.Clash(Element.Earth, 4, Element.Wind, 4);
        Assert.Null(result.Winner);
        Assert.Equal(Element.Sand, result.Child);
    }

    [Fact]
    public void Neighbours_react_without_cancelling()
    {
        var result = ElementRules.Clash(Element.Water, 2, Element.Wind, 6);
        Assert.True(result.BothContinue);
        Assert.Equal(Element.Frost, result.Child);
        Assert.Equal(2, result.ChildMagnitude);
    }

    [Fact]
    public void Dark_and_the_world_encroach_and_hurt_each_other()
    {
        Assert.True(ElementRules.Clash(Element.Dark, 3, Element.Earth, 3).Encroachment);
        Assert.Equal(Tuning.DarkWorldMultiplier, ElementRules.DamageMultiplier(Element.Dark, Element.Fire));
        Assert.Equal(Tuning.DarkWorldMultiplier, ElementRules.DamageMultiplier(Element.Water, Element.Dark));
        Assert.Equal(1.0, ElementRules.DamageMultiplier(Element.Fire, Element.Water));
    }

    [Theory]
    [InlineData(Element.Fire, Element.Wind, 5)]
    [InlineData(Element.Wind, Element.Water, 5)]
    [InlineData(Element.Earth, Element.Water, 2)]
    [InlineData(Element.Earth, Element.Fire, 1)]
    [InlineData(Element.Fire, Element.Water, 1)]
    [InlineData(Element.Earth, Element.Wind, 1)]
    public void Assist_ratings_match_the_rulebook(Element a, Element b, int rating) =>
        Assert.Equal(rating, ElementRules.AssistRating(a, b));

    [Fact]
    public void Every_element_has_a_status_effect()
    {
        foreach (var e in Enum.GetValues<Element>())
            ElementRules.Status(e);
        Assert.Equal(StatusEffect.Burn, ElementRules.Status(Element.Fire));
        Assert.Equal(StatusEffect.Stillness, ElementRules.Status(Element.Dark));
    }
}
