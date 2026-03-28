using System.Text.RegularExpressions;

namespace Count_Tools.Utils;

/// <summary>
/// Utility class providing helper methods for string manipulation, specifically for cleaning CNC file names.
/// </summary>
public class HelperUtil
{
    /// <summary>
    /// Cleans a CNC file name by removing extensions, version numbers, and test suffixes.
    /// </summary>
    /// <param name="input">The original file name.</param>
    /// <returns>A cleaned version of the file name used for grouping or reporting.</returns>
    public static string CleanFileName(string input)
    {
        string pattern = @"(?i)^(?<base>.*)\d(?:_Test)?\.EIA$";
        string replacement = "${base}";

        if (string.IsNullOrWhiteSpace(input))
            return input;

        if (Regex.IsMatch(input, pattern))
        {
            string modified = Regex.Replace(input, pattern, replacement);
            Console.WriteLine($"CONVERTING {input} to---> {modified}");
            return modified;
        }
        else
        {
            string fallbackPattern = @"(?i)\.EIA$";
            if (Regex.IsMatch(input, fallbackPattern))
            {
                string modified = Regex.Replace(input, fallbackPattern, "");
                modified = modified.TrimEnd('.', '`', ';', '-', '_', ' ');
                Console.WriteLine($"CONVERTING {input} to---> {modified}");
                return modified;
            }

            Console.WriteLine($" NOT CONVERTED....{input}");
            return input;
        }
    }

    /// <summary>
    /// Removes the ".EIA" extension and a trailing '1' if present.
    /// </summary>
    /// <param name="input">The original file name.</param>
    /// <returns>The file name with "1.EIA" removed if it matched the pattern.</returns>
    public static string RemoveDotEia(string input)
    {
        string pattern = @"(?i)1\.EIA$";
        string replacement = "";
        if (string.IsNullOrWhiteSpace(input))
            return input;
        if(Regex.IsMatch(input, pattern))
        {
            string modified = Regex.Replace(input, pattern, replacement);
            Console.WriteLine($"EIA REMOVAL-----CONVERTING {input} to---> {modified}");
            return modified;
        }
        else
        {
            Console.WriteLine($" EIA FAILED-----NOT CONVERTED....{input}");
            return input;
        }
    }
}