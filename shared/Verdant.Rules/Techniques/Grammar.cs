using Verdant.Rules.Elements;

namespace Verdant.Rules.Techniques;

/// <summary>How a technique leaves you: the learnable techniques (note 02).</summary>
public enum Delivery
{
    Emission,
    Barrier,
    Shift,
    Aura,
    Inscription,
    Summoning,
}

/// <summary>What a technique does: the universal verbs, from the Arcane Inscription list (note 02).</summary>
public enum Component
{
    Abjurative,
    Charm,
    Emissive,
    Elemental,
    Illusion,
    Rejuvenative,
    Revelation,
    Soulcraft,
    Translocation,
    Transmutation,
}

public enum SourceKind
{
    RawSpirit,
    Element,
    Innate,
}

/// <summary>What the energy is made of.</summary>
public sealed record TechniqueSource(SourceKind Kind, Element? Element = null, string? InnateId = null)
{
    public static TechniqueSource Raw { get; } = new(SourceKind.RawSpirit);
    public static TechniqueSource Of(Element element) => new(SourceKind.Element, Element: element);
    public static TechniqueSource Innate(string innateId) => new(SourceKind.Innate, InnateId: innateId);
}

public enum RangeModifier
{
    Short, // touch or short: ×1
    Medium,
    Long,
}

public enum AreaModifier
{
    Single,
    Small,
    Large,
}

public enum Duration
{
    Instant,
    Sustained,
}

/// <param name="Magnitude">Potency in ⚡ units: bolt potency for Emissive, barrier HP ÷ 4 for Abjurative, and so on.</param>
public sealed record ComponentUse(Component Component, int Magnitude = 1);

/// <summary>A self-imposed weakness (fighting styles, binding vows) that lowers the cost (note 02).</summary>
public sealed record Restriction(string Name, double PowerDiscount);

/// <summary>Source + Delivery + Components + Modifiers (note 02).</summary>
public sealed record Technique(
    string Name,
    TechniqueSource Source,
    Delivery Delivery,
    IReadOnlyList<ComponentUse> Components,
    RangeModifier Range = RangeModifier.Short,
    AreaModifier Area = AreaModifier.Single,
    int Count = 1,
    Duration Duration = Duration.Instant,
    bool Homing = false,
    bool Fast = false,
    IReadOnlyList<Restriction>? Restrictions = null);

/// <summary>What the caster brings: the delivery's level and anything that grants synergy or unlocks components.</summary>
public sealed record CasterProfile(
    int DeliveryLevel,
    int SpiritualControl = 0,
    IReadOnlySet<Delivery>? KnownDeliveries = null,
    bool HasElementalAffinity = false,
    IReadOnlySet<Component>? UnlockedComponents = null);
