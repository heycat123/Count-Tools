using System.Text.RegularExpressions;
using Count_Tools.Entities;
using Count_Tools.Utils;

namespace Count_Tools.Services;

/// <summary>
/// Service for generating analytical reports on tool usage across CNC programs and machines.
/// </summary>
public class ReportingService
{
    /// <summary>
    /// Calculates the average number of tools used per program in a collection.
    /// </summary>
    /// <param name="programs">The collection of CNC programs.</param>
    /// <returns>The average number of tools used.</returns>
    public double AverageToolsUsed(CncProgramCollection programs)
    {
        double avg = (double)programs.AllTools.Count/programs.CncPrograms.Count;
        return avg;
    }
    
    /// <summary>
    /// Calculates the average number of tools used per program for a specific machine.
    /// </summary>
    /// <param name="machine">The machine to analyze.</param>
    /// <returns>The average number of tools used.</returns>
    public double AverageToolsUsed(Machine machine)
    {
        var programs = machine.MachinePrograms;
        double avg = (double)programs.AllTools.Count/programs.CncPrograms.Count;
        return avg;
    }

    /// <summary>
    /// Identifies the top five most frequently used tools in a program collection.
    /// </summary>
    /// <param name="programs">The collection of CNC programs.</param>
    /// <returns>A dictionary mapping tools to their usage counts.</returns>
    public Dictionary<Tool, int> TopFiveUsedTools(CncProgramCollection programs)
    {
        List<Tool> topTools = programs.AllTools;
        Dictionary<Tool, int> topFiveTools = topTools
            .GroupBy(t=>t.Name)
            .Select(group=> new
                {
                    Name = group.First(),
                    Count = group.Count()
                })
            .OrderByDescending(x=> x.Count)
            .Take(5)
            .ToDictionary(x => x.Name, x => x.Count);
        return topFiveTools;
    }

    /// <summary>
    /// Extracts a unique list of tools and their usage counts from a program collection.
    /// </summary>
    /// <param name="programs">The collection of CNC programs.</param>
    /// <returns>A dictionary of unique tools and their counts.</returns>
    public Dictionary<Tool, int> UniqueTools(CncProgramCollection programs)
    {
        List<Tool> allTools = programs.AllTools;
        Dictionary<Tool, int> uniqueTools = allTools
            .GroupBy(t => t.Name)
            .Select(group => new
            {
                Tool = group.First(),
                Count = group.Count()

            })
            .ToDictionary(x => x.Tool, x => x.Count);
        return uniqueTools;
    }
    
    /// <summary>
    /// Extracts a unique list of tools and their usage counts for a specific machine.
    /// </summary>
    /// <param name="machine">The machine to analyze.</param>
    /// <returns>A dictionary of unique tools and their counts.</returns>
    public Dictionary<Tool, int> UniqueTools(Machine machine)
    {
        var programs = machine.MachinePrograms;
        List<Tool> allTools = programs.AllTools;
        Dictionary<Tool, int> uniqueTools = allTools
            .GroupBy(t => t.Name)
            .Select(group => new
            {
                Tool = group.First(),
                Count = group.Count()

            })
            .ToDictionary(x => x.Tool, x => x.Count);
        return uniqueTools;
    }
    
    /// <summary>
    /// Generates a report of unique tools including their associated T-numbers and turret locations.
    /// </summary>
    /// <param name="machine">The machine to analyze.</param>
    /// <returns>A dictionary mapping tool names to a tuple of T-numbers, turret location string, and usage count.</returns>
    public Dictionary<string, (List<string> TNumbers, string turretLocation, int UseCount)> UniqueToolsWithTNumbers(Machine machine)
    {
        var allTools = machine.MachinePrograms.AllTools;

        return allTools
            .GroupBy(t => t.Name)
            .ToDictionary(
                g => g.Key,
                g => (
                    g.Select(t => t.TNumber)
                        .Where(tn => !string.IsNullOrWhiteSpace(tn))
                        .Distinct()
                        .OrderBy(tn => tn)
                        .ToList(),
                    string.Join(", ", g.Select(t => t.TurretLocation.ToString())
                        .Distinct()
                        .OrderBy(loc => loc)),
                    g.Count()
                )
            );
    }

    /// <summary>
    /// Filters programs by those using tools from a specific manufacturer/group.
    /// </summary>
    /// <param name="machine">The machine to analyze.</param>
    /// <param name="toolGroup">The name of the tool manufacturer or group.</param>
    /// <returns>A dictionary mapping clean file names to the subset of matching tools used in that program.</returns>
    public Dictionary<string, ToolCollection> FilterByToolGroup(Machine machine, string toolGroup)
    {
        var allowedTools = machine.ToolList.FilterByManufacture(toolGroup).Tools;

        var allowedToolNums = new HashSet<string>(
            allowedTools.Select(t => t.TNumber),
            StringComparer.OrdinalIgnoreCase
        );

        return machine.MachinePrograms
            .Select(program =>
            {
                var matchingList = program.ToolsUsed.Tools
                    .Where(t => allowedToolNums.Contains(t.TNumber))
                    .ToList();

                var matchingTools = new ToolCollection();
                matchingTools.addRange(new ToolCollection(matchingList));

                return new
                {
                    CleanName = HelperUtil.CleanFileName(program.FileName),
                    program.FileName,
                    MatchingTools = matchingTools
                };
            })
            .Where(x => x.MatchingTools.Tools.Count > 0)
            .GroupBy(x => x.CleanName, StringComparer.OrdinalIgnoreCase)
            .Select(g =>
            {
                if (g.Count() > 1)
                    Console.WriteLine($"DUPLICATE KEY SKIPPED: '{g.Key}' ({g.Count()} items). Keeping first.");

                return g.First();
            })
            .ToDictionary(x => x.CleanName, x => x.MatchingTools, StringComparer.OrdinalIgnoreCase);
    }
}

