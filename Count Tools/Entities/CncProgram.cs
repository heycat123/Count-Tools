namespace Count_Tools.Entities;

/// <summary>
/// Represents a CNC program file and its parsed tool data.
/// </summary>
public class CncProgram
{
    /// <summary>
    /// Gets or sets the name of the CNC program file.
    /// </summary>
    public string FileName { get; set; }

    /// <summary>
    /// Gets or sets the full file path to the CNC program.
    /// </summary>
    public string FilePath { get; set; }

    /// <summary>
    /// Gets or sets the collection of tools extracted from this program.
    /// </summary>
    public ToolCollection ToolsUsed { get; set; } = new ToolCollection();

    /// <summary>
    /// Initializes a new instance of the <see cref="CncProgram"/> class.
    /// </summary>
    /// <param name="filePath">The full path to the CNC program file.</param>
    public CncProgram(string filePath)
    {
        FilePath = filePath;
        FileName = Path.GetFileName(filePath);
    }

    /// <summary>
    /// Adds a tool to the program's tool collection.
    /// </summary>
    /// <param name="tool">The tool to add.</param>
    public void AddTool(Tool tool)
    {
        ToolsUsed.add(tool);
    }
}