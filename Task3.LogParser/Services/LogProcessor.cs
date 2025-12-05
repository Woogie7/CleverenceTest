namespace Task3.LogParser;

public class LogProcessor
{
    private readonly List<ILogParser> _parsers;

    public LogProcessor(IEnumerable<ILogParser> parsers)
    {
        _parsers = new List<ILogParser>(parsers);
    }
    
    public void Process(string inputFilePath, string outputFilePath, string problemFilePath = "problems.txt")
    {
        using var inputFile = new StreamReader(inputFilePath);
        using var outputFile = new StreamWriter(outputFilePath);
        using var problemFile = new StreamWriter(problemFilePath);

        string line;
        while ((line = inputFile.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            LogEntry entry = null;
            bool isParsed = false;

            foreach (var parser in _parsers)
            {
                if (parser.TryParse(line, out entry))
                {
                    isParsed = true;
                    break;
                }
            }

            if (isParsed)
            {
                outputFile.WriteLine(entry.ToString());
            }
            else
            {
                problemFile.WriteLine(line);
            }
        }
    }
}