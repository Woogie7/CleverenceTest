namespace Task3.LogParser;

public interface ILogParser
{
    bool TryParse(string rawLine, out LogEntry entry);
}