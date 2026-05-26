namespace RpgEngine.Components;

/// <summary>
/// Holds the numerical combat and progression stats for a character.
/// Attached to Character — not inherited.
/// </summary>
public class Stats
{
    public int Level { get; set; } = 1;
    public int Experience { get; set; }

    public int MaxHp { get; set; }
    public int Hp { get; set; }

    public int MaxMp { get; set; }
    public int Mp { get; set; }

    public int Attack { get; set; }
    public int Defense { get; set; }
    public int Speed { get; set; }
}
