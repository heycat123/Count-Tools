using Count_Tools.Entities;

namespace Count_Tools.Services.Exporters;

/// <summary>
/// Implementation of <see cref="IReportExporter"/> for displaying reports on the console.
/// </summary>
public class ConsoleWriter: IReportExporter
{
    /// <summary>
    /// Displays the top five most used tools for a machine.
    /// </summary>
    /// <param name="machine">The machine to analyze.</param>
    public void TopTools(Machine machine)
    {
        ReportingService _reportingService = new ReportingService();
        Dictionary<Tool, int> tools = _reportingService.TopFiveUsedTools(machine.MachinePrograms);
        Console.WriteLine("\n--- Top 5 Most Used Tools ---");
        int i = 0;
        foreach (var tool in tools)
        {
            i++;
            Console.WriteLine($"{i}: {tool.Key.Name} - {tool.Value} times used");
        }
    }

    /// <summary>
    /// Displays unique tools and their usage counts for a machine.
    /// </summary>
    /// <param name="machine">The machine to analyze.</param>
    public void UniqueTools(Machine machine)
    {
        ReportingService _reportingService = new ReportingService();
        Dictionary<Tool, int> tools = _reportingService.UniqueTools(machine.MachinePrograms);
        Console.WriteLine("\n--- Unique Tools ---");
        int i = 0;
        foreach (var tool in tools)
        {
            i++;
            Console.WriteLine($"{i}: {tool.Key.Name} - {tool.Value} occurrences");
        }
    }

    /// <summary>
    /// Not implemented for ConsoleWriter.
    /// </summary>
    public void AllTools(Machine machine)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Displays the average number of tools used per program for a machine.
    /// </summary>
    /// <param name="machine">The machine to analyze.</param>
    public void PrintAverageToolsUsedPerProgram(Machine machine)
    {
        ReportingService _reportingService = new ReportingService();
        Console.WriteLine(
            $"{machine.MachinePrograms.CncPrograms.Count} programs use an average of {_reportingService.AverageToolsUsed(machine.MachinePrograms)} tools per program");
    }
}