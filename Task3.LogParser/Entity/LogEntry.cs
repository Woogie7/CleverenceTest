namespace Task3.LogParser;

public class LogEntry
{
    public string Date { get; set; } 
    public string Time { get; set; } 
    public string Level { get; set; } 
    public string CallerMethod { get; set; } 
    public string Message { get; set; } 
    
    public override string ToString()
    {
        return $"{Date}\t{Time}\t{Level}\t{CallerMethod}\t{Message}";
    }
}