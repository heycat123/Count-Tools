namespace Count_Tools.Entities;

/// <summary>
/// Represents a directory on the file system associated with a CNC machine.
/// </summary>
public class MachineDirectory
{
    /// <summary>
    /// Gets or sets the full path to the directory.
    /// </summary>
    public string Path {get; set;}

    /// <summary>
    /// Initializes a new instance of the <see cref="MachineDirectory"/> class.
    /// </summary>
    /// <param name="path">The full path of the directory.</param>
    public MachineDirectory(string path)
    {
        Path = path;
    }
}