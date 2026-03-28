namespace Count_Tools.Entities;

/// <summary>
/// Represents a tool used in a CNC machine.
/// </summary>
public class Tool
{
    /// <summary>
    /// Gets or sets the name/description of the tool.
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Gets or sets the T-number assigned to the tool.
    /// </summary>
    public string TNumber { get; set; } = "";

    /// <summary>
    /// Gets or sets the turret location where the tool is mounted (if applicable).
    /// </summary>
    public Turret TurretLocation { get; set; } = Turret.None;

    /// <summary>
    /// Gets or sets the manufacturer of the tool.
    /// </summary>
    public string Manufacturer { get; set; } = "";

    /// <summary>
    /// Initializes a new instance of the <see cref="Tool"/> class with turret information.
    /// </summary>
    /// <param name="name">The name/description of the tool.</param>
    /// <param name="tNumber">The T-number of the tool.</param>
    /// <param name="turretLocation">The turret location of the tool.</param>
    public Tool(String name, String tNumber, Turret turretLocation)
    {
        Name = name;
        TNumber = tNumber;
        TurretLocation = turretLocation;
    }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="Tool"/> class with manufacturer information.
    /// </summary>
    /// <param name="name">The name/description of the tool.</param>
    /// <param name="tNumber">The T-number of the tool.</param>
    /// <param name="manufacturer">The manufacturer of the tool.</param>
    public Tool(String name, String tNumber, String manufacturer)
    {
        Name = name;
        TNumber = tNumber;
        Manufacturer = manufacturer;
    }
}

