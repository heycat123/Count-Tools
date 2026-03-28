using Count_Tools.Entities;
using Count_Tools.Services;
using Count_Tools.Services.Exporters;


namespace Count_Tools;

/// <summary>
/// Controller class that orchestrates the program analysis workflow.
/// </summary>
public class AppController
{
    /// <summary>
    /// Service for finding and loading CNC program files from the file system.
    /// </summary>
    public readonly FileSearchService _fileSearchService;

    /// <summary>
    /// Service for parsing tool information from CNC program headers.
    /// </summary>
    public readonly ParseProgramService _parseProgramService;

    /// <summary>
    /// Service for calculating tool usage statistics and generating reports.
    /// </summary>
    public readonly ReportingService _reportingService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppController"/> class.
    /// </summary>
    public AppController()
    {
        _fileSearchService = new FileSearchService();
        _parseProgramService = new ParseProgramService();
        _reportingService = new ReportingService();
    }

    /// <summary>
    /// Runs the program analysis for the specified machine.
    /// </summary>
    /// <param name="machine">The machine configuration to analyze.</param>
    public void Run(Machine machine)
    {
        ConsoleWriter ConsoleWriter = new ConsoleWriter();
        ExcelWriter excelWriter =
            new ExcelWriter(
                "C:\\Users\\u4ac_fle\\OneDrive - HOERBIGER\\Documents\\Rider Proejects\\Count Tools\\Count Tools\\Test Data\\Excel Reports");

        foreach (var dir in machine.MachineDirectories)
        {
            Console.WriteLine($"Starting analysis in: {dir.Path}");
            var programsInDir = _fileSearchService.LoadProgramsFromDirectory(dir.Path);
            machine.MachinePrograms.AddRange(programsInDir);
        }

        Console.WriteLine($"Found {machine.MachinePrograms.CncPrograms.Count} programs.");

        foreach (var program in machine.MachinePrograms)
        {
            _parseProgramService.ParseToolHeader(program);
            Console.WriteLine($"Parsed {program.FileName}");
        }

        Console.WriteLine("Analysis complete.");
        Console.WriteLine($"Parsed {machine.MachinePrograms.CncPrograms.Count} programs");

        excelWriter.ProgramsWithToolGroup("Niagara Programs", machine, "Niagara");
    }
}