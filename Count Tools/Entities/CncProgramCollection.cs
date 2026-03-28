using System.Collections;

namespace Count_Tools.Entities;

/// <summary>
/// A collection of CNC programs that provides utility methods for aggregation and iteration.
/// </summary>
public class CncProgramCollection: IEnumerable<CncProgram>
{
    /// <summary>
    /// Gets or sets the list of CNC programs in the collection.
    /// </summary>
    public List<CncProgram> CncPrograms { get; set; } = new List<CncProgram>();

    /// <summary>
    /// Gets a flattened list of all tools used across all programs in the collection.
    /// </summary>
    public List<Tool> AllTools => CncPrograms.SelectMany(p => p.ToolsUsed.Tools).ToList();

    /// <summary>
    /// Adds a single CNC program to the collection.
    /// </summary>
    /// <param name="program">The program to add.</param>
    public void Add(CncProgram program)
    {
        CncPrograms.Add(program);
    }
    
    /// <summary>
    /// Gets the number of programs in the collection.
    /// </summary>
    /// <returns>The count of programs.</returns>
    public int Count()
    {
        return CncPrograms.Count;
    }


    /// <summary>
    /// Returns an enumerator that iterates through the collection of programs.
    /// </summary>
    /// <returns>An enumerator for <see cref="CncProgram"/>.</returns>
    public IEnumerator<CncProgram> GetEnumerator()
    {
        return CncPrograms.GetEnumerator(); 
    }

    /// <summary>
    /// Returns an enumerator that iterates through the collection.
    /// </summary>
    /// <returns>An <see cref="IEnumerator"/> object.</returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    /// <summary>
    /// Adds a range of programs from another collection to this one.
    /// </summary>
    /// <param name="programsInDir">The collection of programs to add.</param>
    public void AddRange(CncProgramCollection programsInDir)
    {
        CncPrograms.AddRange(programsInDir.CncPrograms);
    }
}