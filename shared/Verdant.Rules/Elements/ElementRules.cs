namespace Verdant.Rules.Elements;

/// <summary>The four primaries, their six lore "children", and Dark (note 06).</summary>
public enum Element
{
    Earth,
    Fire,
    Water,
    Wind,
    Metal,  // Earth + Fire: metal, magma
    Flora,  // Earth + Water: soil, mud, flora
    Sand,   // Earth + Wind: sand, dust
    Steam,  // Fire + Water: steam, clouds
    Scorch, // Fire + Wind: scorch, mirages
    Frost,  // Water + Wind: frost, ice, mist, fog
    Dark,   // Loathed by the Elements
}

public enum StatusEffect
{
    Burn,
    Soak,
    Stagger,
    Push,
    Sunder,
    Root,
    Blind,
    Scald,
    Haze,
    Chill,
    Stillness,
}

public enum ElementRelation
{
    Same,
    Opposite,
    Neighbour,
    DarkVersusWorld,
    Unrelated,
}

/// <param name="Winner">The element that pushes through, or null on a tie or when nothing cancels.</param>
/// <param name="WinnerRemaining">The winner's magnitude left after the clash.</param>
/// <param name="Child">The element the collision produces, if any.</param>
/// <param name="BothContinue">True when neither side cancels the other.</param>
/// <param name="Encroachment">True when Dark meets the world: each eats into and rebuilds on the other.</param>
public sealed record ClashResult(
    Element? Winner,
    double WinnerRemaining,
    Element? Child,
    double ChildMagnitude,
    bool BothContinue,
    bool Encroachment);

/// <summary>Element relationships, reactions and status effects (note 06).</summary>
public static class ElementRules
{
    public static bool IsPrimary(Element e) => e is Element.Earth or Element.Fire or Element.Water or Element.Wind;

    public static bool IsMixed(Element e) =>
        e is Element.Metal or Element.Flora or Element.Sand or Element.Steam or Element.Scorch or Element.Frost;

    /// <summary>The two axes: heat (Fire ↔ Water) and form (Earth ↔ Wind).</summary>
    public static Element Opposite(Element primary) => primary switch
    {
        Element.Fire => Element.Water,
        Element.Water => Element.Fire,
        Element.Earth => Element.Wind,
        Element.Wind => Element.Earth,
        _ => throw new ArgumentException($"{primary} isn't a primary element.", nameof(primary)),
    };

    public static ElementRelation Relation(Element a, Element b)
    {
        if (a == b) return ElementRelation.Same;
        if (a == Element.Dark || b == Element.Dark) return ElementRelation.DarkVersusWorld;
        if (!IsPrimary(a) || !IsPrimary(b)) return ElementRelation.Unrelated;
        return Opposite(a) == b ? ElementRelation.Opposite : ElementRelation.Neighbour;
    }

    /// <summary>What two different primaries make together (the Soul Breather's second generation).</summary>
    public static Element? Child(Element a, Element b)
    {
        if (a == b || !IsPrimary(a) || !IsPrimary(b)) return null;
        return Pair(a, b) switch
        {
            (Element.Earth, Element.Fire) => Element.Metal,
            (Element.Earth, Element.Water) => Element.Flora,
            (Element.Earth, Element.Wind) => Element.Sand,
            (Element.Fire, Element.Water) => Element.Steam,
            (Element.Fire, Element.Wind) => Element.Scorch,
            (Element.Water, Element.Wind) => Element.Frost,
            _ => null,
        };
    }

    public static (Element, Element)? Parents(Element mixed) => mixed switch
    {
        Element.Metal => (Element.Earth, Element.Fire),
        Element.Flora => (Element.Earth, Element.Water),
        Element.Sand => (Element.Earth, Element.Wind),
        Element.Steam => (Element.Fire, Element.Water),
        Element.Scorch => (Element.Fire, Element.Wind),
        Element.Frost => (Element.Water, Element.Wind),
        _ => null,
    };

    public static StatusEffect Status(Element e) => e switch
    {
        Element.Fire => StatusEffect.Burn,
        Element.Water => StatusEffect.Soak,
        Element.Earth => StatusEffect.Stagger,
        Element.Wind => StatusEffect.Push,
        Element.Metal => StatusEffect.Sunder,
        Element.Flora => StatusEffect.Root,
        Element.Sand => StatusEffect.Blind,
        Element.Steam => StatusEffect.Scald,
        Element.Scorch => StatusEffect.Haze,
        Element.Frost => StatusEffect.Chill,
        Element.Dark => StatusEffect.Stillness,
        _ => throw new ArgumentOutOfRangeException(nameof(e)),
    };

    /// <summary>How strongly two primaries boost each other when combined, from 1 (+) to 5 (+++++). From the rulebook's assist table.</summary>
    public static int AssistRating(Element a, Element b)
    {
        if (a == b || !IsPrimary(a) || !IsPrimary(b)) return 0;
        return Pair(a, b) switch
        {
            (Element.Fire, Element.Wind) or (Element.Water, Element.Wind) => 5,
            (Element.Earth, Element.Water) => 2,
            _ => 1, // Earth–Fire, Earth–Wind, Fire–Water
        };
    }

    /// <summary>Dark and the world are each other's weakness; everything else is neutral.</summary>
    public static double DamageMultiplier(Element attacker, Element defender) =>
        Relation(attacker, defender) == ElementRelation.DarkVersusWorld ? Tuning.DarkWorldMultiplier : 1.0;

    /// <summary>
    /// Two techniques collide. Opposites: the bigger magnitude wins with the difference, and the collision makes their child.
    /// Neighbours: neither cancels, and they react into their child. Dark meeting the world: encroachment.
    /// </summary>
    public static ClashResult Clash(Element a, double magnitudeA, Element b, double magnitudeB)
    {
        var relation = Relation(a, b);
        var childMagnitude = Math.Min(magnitudeA, magnitudeB);

        return relation switch
        {
            ElementRelation.Opposite when magnitudeA > magnitudeB =>
                new ClashResult(a, magnitudeA - magnitudeB, Child(a, b), childMagnitude, false, false),
            ElementRelation.Opposite when magnitudeB > magnitudeA =>
                new ClashResult(b, magnitudeB - magnitudeA, Child(a, b), childMagnitude, false, false),
            ElementRelation.Opposite =>
                new ClashResult(null, 0, Child(a, b), childMagnitude, false, false),
            ElementRelation.Neighbour =>
                new ClashResult(null, 0, Child(a, b), childMagnitude, true, false),
            ElementRelation.DarkVersusWorld =>
                new ClashResult(null, 0, null, 0, false, true),
            _ => new ClashResult(null, 0, null, 0, true, false),
        };
    }

    private static (Element, Element) Pair(Element a, Element b) => a <= b ? (a, b) : (b, a);
}
