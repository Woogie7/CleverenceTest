using System.Text.RegularExpressions;

namespace Task3.LogParser;

public class LogFormat2Parser : ILogParser
{
    private static readonly Regex Regex2 = new Regex(
        @"^(?<Date>\d{4}-\d{2}-\d{2})\s" +                 
        @"(?<Time>\d{2}:\d{2}:\d{2}\.\d{4})\|\s*" +       
        @"(?<Level>[A-Z]+)\s*\|" +                        
        @"\d+\|" +                                
        @"(?<CallerMethod>[^|]+)\|" +                 
        @"\s*(?<Message>.*)$",                    
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private const string SourceDateFormat = "yyyy-MM-dd";

    public bool TryParse(string rawLine, out LogEntry entry)
    {
        entry = null;
        var match = Regex2.Match(rawLine);
        
        if (!match.Success) return false;
        
        entry = new LogEntry
        {
            Date = LogStandardizer.ReformatDate(match.Groups["Date"].Value, SourceDateFormat),
            Time = match.Groups["Time"].Value,
            Level = LogStandardizer.StandardizeLevel(match.Groups["Level"].Value),
            CallerMethod = match.Groups["CallerMethod"].Value.Trim(),
            Message = match.Groups["Message"].Value.Trim()
        };
        return true;
    }
}