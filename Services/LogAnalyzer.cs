public class LogAnalyzer
{
    private List<LogEvent> logs;

    public LogAnalyzer(List<LogEvent> logs)
    {
        this.logs = logs;
    }
    
    public List<LogEvent> FilterByLevel(List<LogEvent> events, string Level)
    {
        return events
            .Where (log => log.Level == Level.ToUpper())
            .ToList();
    }

    public List<LogEvent> FilterBySource(List<LogEvent> events, string source)
    {
        return events
            .Where(log => log.Source == source)
            .ToList();
    }

    public List<LogEvent> SortByLevel(List<LogEvent> events)
    {
        return events
            .OrderBy(log => log.Level)
            .ToList();
    }

    public List<LogEvent> SortBySource(List<LogEvent> events)
    {
        return events
            .OrderBy(log => log.Source)
            .ToList();
    }

    public List<LogEvent> SearchByMessage(List<LogEvent> events, string searchText)
    {
        return events
            .Where(log => log.Message.ToUpper().Contains(searchText.ToUpper()))
            .ToList();
    }

    public void GetAllLogs()
    {
          foreach (LogEvent log in logs)
    {
        
        Console.WriteLine($"Level: {log.Level}");
        Console.WriteLine($"Source: {log.Source}");
        Console.WriteLine($"Message: {log.Message}");
        Console.WriteLine();
    }

    Console.WriteLine($"Total Log Events: {logs.Count}");
    }

    public string GetStatistics()
    {
        int totalEntries = logs.Count();

        int infoCount = logs.Count(log => log.Level == "INFO");

        int warningCount = logs.Count(log => log.Level == "WARNING");

        int errorCount = logs.Count(log => log.Level == "ERROR");

        bool containsErrors = logs.Any(log => log.Level == "ERROR");

        string statistics =
            "EVENT LOG ANALYSIS REPORT\n" +
            "=========================\n\n" +
            $"Total entries: {totalEntries}\n" +
            $"INFO entries: {infoCount}\n" +
            $"WARNING entries: {warningCount}\n" +
            $"ERROR entries: {errorCount}\n" +
            $"Contains errors: {containsErrors}\n";

        return statistics;
    }


}