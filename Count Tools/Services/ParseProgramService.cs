using Count_Tools.Entities;

namespace Count_Tools.Services;

/// <summary>
/// Service responsible for parsing CNC program files to extract tool information.
/// </summary>
public class ParseProgramService
{
    /// <summary>
    /// Parses a CNC program to find the tool list from a header matching "TOOL LIST".
    /// </summary>
    /// <param name="program">The CNC program object to populate.</param>
    /// <returns>Currently returns null. <see cref="program"/> is updated in place.</returns>
    public CncProgramCollection ParseToolHeader(CncProgram program)
    {
        string startOfToolListSearchTerm = "TOOL LIST";
        string[] lines = File.ReadAllLines(program.FilePath);
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            switch (line)
            {
                case string s when s.Contains(startOfToolListSearchTerm): //Scan for Start of Upper turret header
                    if (i + 1 < lines.Length)//move from ** TOOL LIST ** to next line
                    {
                        i = i + 1;
                        line = lines[i];
                    }

                    do
                    {
                        program.AddTool(ParseProgramService.ParseToolString(line));
                        i = i + 1;
                        if (i >= lines.Length) break;
                        line = lines[i];
                    } while (line.Contains("(T"));

                    break;
            }
        }

        return null;
    }    
    
    /// <summary>
    /// Parses a CNC program for Upper and Lower turret tool lists.
    /// </summary>
    /// <param name="program">The CNC program object to populate.</param>
    /// <returns>The updated collection of tools used in the program.</returns>
    public ToolCollection ParseUpperLowerToolHeaders(CncProgram program)
    {
        if(!File.Exists(program.FilePath)) return program.ToolsUsed;

        try
        {
            string upperTurretSearchTerm = "UPPER TURRET TOOLS";
            string lowerTurretSearchTerm = "LOWER TURRET TOOLS";
            string[] lines = File.ReadAllLines(program.FilePath);
            for(int i = 0;i < lines.Length; i++)
            {
                string line = lines[i];

                switch (line)
                {
                    case string s when s.Contains(upperTurretSearchTerm): 

                        if (i + 2 < lines.Length)
                        {
                            i = i + 2;
                            line = lines[i];
                        }

                        do
                        {
                            program.AddTool(ParseToolString(line, Turret.Upper));
                            i = i + 1;
                            if (i >= lines.Length) break;
                            line = lines[i];
                        } while (line.Contains("(T"));

                        break;
                    case string s when s.Contains(lowerTurretSearchTerm): 

                        if (i + 2 < lines.Length)
                        {
                            i = i + 2;
                            line = lines[i];
                        }

                        do
                        {
                            program.AddTool(ParseToolString(line, Turret.Lower));
                            i = i + 1;
                            if (i >= lines.Length) break;
                            line = lines[i];
                        } while (line.Contains("(T"));

                        break;
                    default:
                        break;
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
        
        return program.ToolsUsed;
    }

    /// <summary>
    /// Parses a single line from a CNC program to extract tool name and number.
    /// </summary>
    /// <param name="line">The line of text to parse.</param>
    /// <param name="turret">The turret location for the tool.</param>
    /// <returns>A new <see cref="Tool"/> object.</returns>
    public static Tool ParseToolString(String line, Turret turret)
    {
        try
        { 
            string[] toolParts = line.Split("|");
            string tNumber = toolParts[0].Substring(1).Trim().TrimStart('('); 
            string name = toolParts[1].Trim().TrimEnd(')');
            return new Tool(name, tNumber, turret);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    /// <summary>
    /// Parses a single line to extract tool information, assuming no turret location.
    /// </summary>
    /// <param name="line">The line of text to parse.</param>
    /// <returns>A new <see cref="Tool"/> object with <see cref="Turret.None"/>.</returns>
    public static Tool ParseToolString(String line)
    {
        return ParseToolString(line, Turret.None);
    }
}