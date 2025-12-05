namespace Task3.LogParser;

using System.Text.RegularExpressions;

public class LogFormat1Parser : ILogParser
{
    private static readonly Regex Regex1 = new Regex(
        @"^(?<Date>\d{2}\.\d{2}\.\d{4})\s" +       
        @"(?<Time>\d{2}:\d{2}:\d{2}\.\d{3})\s+" +  
        @"(?<Level>[A-Z]+)\s+" +               
        @"(?<Message>.*)$",                     
        RegexOptions.Compiled | RegexOptions.CultureInvariant);
    
    private const string SourceDateFormat = "dd.MM.yyyy";

    public bool TryParse(string rawLine, out LogEntry entry)
    {
        entry = null;
        var match = Regex1.Match(rawLine);
        
        if (!match.Success) return false;
        
        entry = new LogEntry
        {
            Date = LogStandardizer.ReformatDate(match.Groups["Date"].Value, SourceDateFormat),
            Time = match.Groups["Time"].Value,
            Level = LogStandardizer.StandardizeLevel(match.Groups["Level"].Value),
            CallerMethod = "DEFAULT",
            Message = match.Groups["Message"].Value.Trim()
        };
        return true;
    }
}