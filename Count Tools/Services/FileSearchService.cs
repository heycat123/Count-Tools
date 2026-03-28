using Count_Tools.Entities;

namespace Count_Tools.Services;

/// <summary>
/// Service responsible for scanning the file system to locate CNC program files.
/// </summary>
public class FileSearchService
{
    /// <summary>
    /// Loads CNC programs from the specified directory by searching for files with the ".EIA" extension.
    /// </summary>
    /// <param name="dir">The path to the directory to scan.</param>
    /// <returns>A collection of <see cref="CncProgram"/> objects found in the directory.</returns>
    public CncProgramCollection LoadProgramsFromDirectory(string dir)
    {
        CncProgramCollection programs = new CncProgramCollection();
        
        try
        {
            string[] filePaths = Directory.GetFiles(dir, "*.EIA");
            foreach (var filePath in filePaths)
            {
                var program = new CncProgram(filePath);
                programs.Add(program);
            }

            return programs;
        }
        catch (Exception e)
        {
            Console.WriteLine($"Error scanning directory {dir}: {e.Message}");
            return programs;
        }
    }
}