namespace Verdant.Rules;

public enum Attribute
{
    Strength,
    Agility,
    Durability,
    Spirit,
}

/// <summary>The four primary attributes (rulebook chapter 3).</summary>
public readonly record struct Attributes(int Strength, int Agility, int Durability, int Spirit)
{
    public int Get(Attribute attribute) => attribute switch
    {
        Attribute.Strength => Strength,
        Attribute.Agility => Agility,
        Attribute.Durability => Durability,
        Attribute.Spirit => Spirit,
        _ => throw new ArgumentOutOfRangeException(nameof(attribute)),
    };

    public int MaxHealth => DerivedStats.MaxHealth(Durability);
    public int MaxPool => DerivedStats.MaxPool(Spirit);
}

public static class DerivedStats
{
    public static int MaxHealth(int durability) => durability * Tuning.HealthPerDurability;

    /// <summary>Pool max = Spirit × 10 (note 01).</summary>
    public static int MaxPool(int spirit) => spirit * Tuning.PoolPerSpirit;
}
