namespace Count_Tools.Entities;

/// <summary>
/// Represents a CNC machine and its associated data, including directories to scan,
/// programs found, and known tools.
/// </summary>
public class Machine
{
    /// <summary>
    /// Gets or sets the name of the machine.
    /// </summary>
    public string Name {get; set;}
    public string ResNum {get; set;}
    public string SapNum {get; set;}
    public string Manufacture {get; set;}
    public string SerialNumber {get; set;}
    public string IP {get; set;}

    /// <summary>
    /// Gets or sets the list of directories associated with this machine to scan for programs.
    /// </summary>
    public List<MachineDirectory> MachineDirectories {get; set;}

    /// <summary>
    /// Gets or sets the collection of CNC programs found for this machine.
    /// </summary>
    public CncProgramCollection MachinePrograms { get; set; }

    /// <summary>
    /// Gets or sets the collection of tools known or relevant to this machine.
    /// </summary>
    public ToolCollection ToolList {get; set;} = new ToolCollection();
    
    /// <summary>
    /// Initializes a new instance of the <see cref="Machine"/> class with the specified name.
    /// </summary>
    /// <param name="name">The name of the machine.</param>
    public Machine(string name)
    {
        MachineDirectories = new List<MachineDirectory>();
        MachinePrograms = new CncProgramCollection();
        Name = name;
    }

    /// <summary>
    /// Adds a directory to the machine's list of scan locations.
    /// </summary>
    /// <param name="directory">The machine directory to add.</param>
    public void AddDirectory(MachineDirectory directory)
    {
        MachineDirectories.Add(directory);
    }
    
    /// <summary>
    /// Adds a list of directories to the machine's list of scan locations.
    /// </summary>
    /// <param name="directory">The list of machine directories to add.</param>
    public void AddDirectory(List<MachineDirectory> directory)
    {
        MachineDirectories.AddRange(directory);
    }
    
    /// <summary>
    /// Appends a collection of tools to the machine's tool list.
    /// </summary>
    /// <param name="toolList">The tool collection to append.</param>
    public void Append(ToolCollection toolList)
    {
        ToolList.addRange(toolList);
    }
}