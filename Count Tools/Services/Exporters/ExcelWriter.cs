using System.Runtime.InteropServices.JavaScript;
using System.Text.RegularExpressions;
using Count_Tools.Entities;
using ClosedXML.Excel;
using Count_Tools.Utils;

namespace Count_Tools.Services.Exporters;

/// <summary>
/// Implementation of <see cref="IReportExporter"/> for exporting data to Excel format using ClosedXML.
/// </summary>
public class ExcelWriter: IReportExporter
{
    private string _outputPath;
    private XLWorkbook _workbook;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExcelWriter"/> class with a specified output directory.
    /// </summary>
    /// <param name="outputPath">The directory where the Excel report will be saved.</param>
    public ExcelWriter(string outputPath)
    {
        _outputPath = outputPath;
        _workbook = new XLWorkbook();
    }

    /// <summary>
    /// Not implemented for ExcelWriter.
    /// </summary>
    public void TopTools(Machine machine)
    {
        throw new NotImplementedException();
    }

    /// <summary>
    /// Exports unique tools and their usage counts to an Excel worksheet.
    /// </summary>
    /// <param name="machine">The machine to analyze.</param>
    public void UniqueTools(Machine machine)
    {
        ReportingService _reportingService = new ReportingService();
        Dictionary<Tool, int> tools = _reportingService.UniqueTools(machine.MachinePrograms);
        var worksheet = _workbook.Worksheets.Add("Unique Tools");
        var reportData = tools
            .Select(
                x => new ToolReportRow(
                    x.Key.Name,
                    x.Key.TurretLocation.ToString(),
                    x.Value 
                )
            );
        var table = worksheet.FirstCell().InsertTable(reportData, true);
        table.Field("Name").Name = "Tool Name";
        table.Field("Occurances").Name = "Tool Name Occurrences";
        
        // Auto-fit columns
        worksheet.Columns().AdjustToContents();
        Console.WriteLine($"Exported to {_outputPath}");
        
    }

    /// <summary>
    /// Not implemented for ExcelWriter.
    /// </summary>
    public void AllTools(Machine machine)
    {
        throw new NotImplementedException();
    }

    public void ToolsReport(Machine machine)
    {
        string reportName = "Unique Tools";

        try
        { 
            this.UniqueTools(machine);
            var worksheet = _workbook.Worksheet(reportName);
            //######################
            // add table to worksheet for Machine details (i.e. Number of programs, number of directories, avg # of tools per program used.
            //######################
            var _reportingService = new ReportingService();
            var machineReportData = new List<MachineReportRow> 
            { 
                new MachineReportRow(machine.Name, machine.MachinePrograms.CncPrograms.Count, machine.MachineDirectories.Count, _reportingService.AverageToolsUsed(machine)) 
            };                       
                  
            var table = worksheet.Cell(1,5).InsertTable(machineReportData, true);
            table.Field("Name").Name = "Machine Name";
            table.Field("ProgramsCount").Name = "Number of Programs";
            table.Field("DirectoriesCount").Name = "Number of directories ";
            
            
            // Auto-fit columns
            worksheet.Columns().AdjustToContents();
            //######################
            //add table to worksheet for programs
            //######################
            var MachineProgramsReportData = machine.MachinePrograms
                .Select(
                    x => new ProgramReportRow(
                        x.FileName,
                        string.Join(',',x.ToolsUsed.FilterUnique()),
                        string.Join(',',x.ToolsUsed.FilterUnique().Tools.Select(tn=>tn.TNumber))
                    )
                );
            table = worksheet.Cell(1,10).InsertTable(MachineProgramsReportData, true);
            table.Field("FileName").Name = "File Name";
            table.Field("ToolsUsedCount").Name = "Tools Used Count";
            table.Field("FilePath").Name = "File Path";
           
            worksheet.Columns().AdjustToContents(); // Auto-fit columns
           
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }
    
    public void TnumberToolsReport(Machine machine)
    {
        string reportName = "Unique Tools with Tnumbers";
        try
        { 
            ReportingService _reportingService = new ReportingService();
            Dictionary<string, (List<string> TNumbers, string turretLocation, int UseCount)> tools = _reportingService.UniqueToolsWithTNumbers(machine);
            var worksheet = _workbook.Worksheets.Add(reportName);
            var reportData = tools
                .Select(
                    x => new ToolReportRowWithTnumberRow(
                        x.Key,
                        string.Join(',',x.Value.TNumbers.Distinct()),
                        x.Value.turretLocation,
                        x.Value.UseCount 
                    )
                );
            var table1 = worksheet.FirstCell().InsertTable(reportData, true);
            table1.Field("Name").Name = "Tool Name";
            table1.Field("Tnumber").Name = "Tool Position";
        
            // Auto-fit columns
            worksheet.Columns().AdjustToContents();
            
            //######################
            // add table to worksheet for Machine details (i.e. Number of programs, number of directories, avg # of tools per program used.
            //######################
            var machineReportData = new List<MachineReportRow> 
            { 
                new MachineReportRow(machine.Name, machine.MachinePrograms.CncPrograms.Count, machine.MachineDirectories.Count, _reportingService.AverageToolsUsed(machine)) 
            };                       
                  
            var table2 = worksheet.Cell(1,6).InsertTable(machineReportData, true);
            table2.Field("Name").Name = "Machine Name";
            table2.Field("ProgramsCount").Name = "Number of Programs";
            table2.Field("DirectoriesCount").Name = "Number of directories ";
            
            
            // Auto-fit columns
            worksheet.Columns().AdjustToContents();
            //######################
            //add table to worksheet for programs
            //######################
            var MachineProgramsReportData = machine.MachinePrograms
                .Select(
                    x => new ProgramReportRow(
                        x.FileName,
                        string.Join(',',x.ToolsUsed.FilterUnique().Tools.Select(t=>t.Name)),
                        string.Join(',',x.ToolsUsed.FilterUnique().Tools.Select(tn=>tn.TNumber))
                    )
                );
            var table3 = worksheet.Cell(1,11).InsertTable(MachineProgramsReportData, true);
            table3.Field("FileName").Name = "File Name";
            table3.Field("ToolsUsed").Name = "Tools Used";
            table3.Field("Tnumber").Name = "Tool Number";
           
            worksheet.Columns().AdjustToContents(); // Auto-fit columns
            Console.WriteLine($"Exported to {_outputPath}");
            this.Save(reportName);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }
    
    public void ProgramsWithToolGroup(String reportName, Machine machine, String toolGroup)
    {
        try
        { 
            ReportingService _reportingService = new ReportingService();
            Dictionary<string, ToolCollection> tools = _reportingService.FilterByToolGroup(machine, toolGroup);
            var worksheet = _workbook.Worksheets.Add(reportName);

            //######################
            //add table to worksheet for programs
            //######################
            var machineProgramsReportData = tools
                .Select(kvp =>
                {
                    var uniqueTools = kvp.Value.FilterUnique().Tools;
                    var fileName = kvp.Key;
                    return new ProgramReportRow(
                        fileName,//removed EIA and 1.EIA from file name
                        string.Join(",", uniqueTools.Select(t => t.Name)),
                        string.Join(",", uniqueTools.Select(t => t.TNumber))
                    );
                })
                .ToList(); // materialize so ClosedXML doesn't re-enumerate unexpectedly

            var table3 = worksheet.Cell(1, 1).InsertTable(machineProgramsReportData, true);
            table3.Field("FileName").Name = "File Name";
            table3.Field("ToolsUsed").Name = "Tools Used";
            table3.Field("Tnumber").Name = "Tool Number";
           
            worksheet.Columns().AdjustToContents(); // Auto-fit columns
            Console.WriteLine($"Exported to {_outputPath}");
            this.Save(reportName);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        
    }

    private void Save(string reportName)
    {
        DateTime utcNow = DateTime.UtcNow;
        TimeZoneInfo esterTZ = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        DateTime easternDateTime = TimeZoneInfo.ConvertTimeFromUtc(utcNow, esterTZ);
        string timestamp = easternDateTime.ToString("yyyy-MM-dd_HH-mm-ss");
        _workbook.SaveAs($"{_outputPath}/{reportName} - {timestamp}.xlsx");
    }
    
}
public record ToolReportRow(string Name, string Turret, int Occurances);
public record ToolReportRowWithTnumberRow(string Name, string Tnumber, string Turret, int Occurances);

public record ProgramReportRow(string FileName, string ToolsUsed, string Tnumber );
public record MachineReportRow(string Name, int ProgramsCount, int DirectoriesCount, double AvgToolsUsed);
