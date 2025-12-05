namespace Task3.LogParser;

public static class LogStandardizer
{
    public static string StandardizeLevel(string inputLevel)
    {
        return inputLevel.ToUpperInvariant() switch
        {
            "INFORMATION" => "INFO", 
            "WARNING" => "WARN",     
            "INFO" => "INFO",
            "WARN" => "WARN",
            "ERROR" => "ERROR",
            "DEBUG" => "DEBUG",
            _ => "UNKNOWN"        
        };
    }
    
    public static string ReformatDate(string dateInput, string sourceFormat)
    {
        if (DateTime.TryParseExact(dateInput, sourceFormat, 
                System.Globalization.CultureInfo.InvariantCulture, 
                System.Globalization.DateTimeStyles.None, out DateTime date))
        {
            return date.ToString("dd-MM-yyyy");
        }
        return dateInput;
    }
}