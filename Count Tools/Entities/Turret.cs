namespace Count_Tools.Entities;

/// <summary>
/// Specifies the turret location of a tool within a CNC machine.
/// </summary>
public enum Turret
{
    /// <summary>Default or unspecified location.</summary>
    None = 0,
    /// <summary>Upper turret location.</summary>
    Upper = 1,
    /// <summary>Lower turret location.</summary>
    Lower = 2
}