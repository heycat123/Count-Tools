namespace Count_Tools.Entities;

/// <summary>
/// A collection of <see cref="Tool"/> objects with filtering and analytical methods.
/// </summary>
public class ToolCollection
{
    /// <summary>
    /// Gets or sets the list of tools in the collection.
    /// </summary>
    public List<Tool> Tools {get; set;} = new List<Tool>();

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolCollection"/> class with a given list of tools.
    /// </summary>
    /// <param name="tools">Initial list of tools.</param>
    public ToolCollection(List<Tool> tools)
    {
        Tools = tools;
    }

    /// <summary>
    /// Initializes an empty instance of the <see cref="ToolCollection"/> class.
    /// </summary>
    public ToolCollection()
    {
    }

    /// <summary>
    /// Adds a tool to the collection.
    /// </summary>
    /// <param name="tool">The tool to add.</param>
    public void add(Tool tool)
    {
        Tools.Add(tool);
    }
    
    /// <summary>
    /// Adds a range of tools from another collection to this one.
    /// </summary>
    /// <param name="tools">The tool collection to append.</param>
    public void addRange(ToolCollection tools)
    {
        Tools.AddRange(tools.Tools);
    }

    /// <summary>
    /// Filters the collection to include only unique tools based on their name.
    /// </summary>
    /// <returns>A new <see cref="ToolCollection"/> containing only unique tools.</returns>
    public ToolCollection FilterUnique()
    {
        return new ToolCollection(Tools.DistinctBy(t=>t.Name).ToList());
    }
    
    /// <summary>
    /// Calculates the average tool count (ratio of total tools to unique tools by name).
    /// </summary>
    /// <returns>The average count.</returns>
    public int averageToolCount()
    {
        return Tools.Count / Tools.DistinctBy(t=>t.Name).Count();
    }

    /// <summary>
    /// Filters the collection by manufacturer name.
    /// </summary>
    /// <param name="manufacturer">The manufacturer name to filter by.</param>
    /// <returns>A new <see cref="ToolCollection"/> containing tools from the specified manufacturer.</returns>
    public ToolCollection FilterByManufacture(string manufacturer)
    {
        return new ToolCollection(Tools.Where(t=>t.Manufacturer == manufacturer).ToList());
    }
}