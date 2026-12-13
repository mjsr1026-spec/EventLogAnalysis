public class LogAnalyzer
{
    private List<LogEvent> logs;

    public LogAnalyzer(List<LogEvent> logs)
    {
        this.logs = logs;
    }
    
    public void FilterByLevel(List<LogEvent> events, string Level)
    {
        List<LogEvent> filteredEvents = events
            .Where (log => log.Level == Level.ToUpper())
            .ToList();
        DisplayResults(filteredEvents);
    }

    public void FilterBySource(List<LogEvent> events, string source)
    {
         List<LogEvent> filteredEvents = events
            .Where(log => log.Source == source)
            .ToList();
        DisplayResults(filteredEvents);
    }

    public void SortByLevel(List<LogEvent> events)
    {
        List<LogEvent> filteredEvents = events
            .OrderBy(log => log.Level)
            .ToList();
        DisplayResults(filteredEvents);
    }

    public void SortBySource(List<LogEvent> events)
    {
         List<LogEvent> filteredEvents = events
            .OrderBy(log => log.Source)
            .ToList();
        DisplayResults(filteredEvents);
    }

    public void SearchByMessage(List<LogEvent> events, string searchText)
    {
        List<LogEvent> filteredEvents = events
            .Where(log => log.Message.ToUpper().Contains(searchText.ToUpper()))
            .ToList();

        DisplayResults(filteredEvents);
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

       private void DisplayResults(List<LogEvent> result)
    {
        if (result.Count == 0)
        {
            Console.WriteLine("No matching entries found.");
            return;
        }

        foreach (LogEvent log in result)
        {
            Console.WriteLine($"Level: {log.Level}");
            Console.WriteLine($"Source: {log.Source}");
            Console.WriteLine($"Message: {log.Message}");
            Console.WriteLine();
        }

        Console.WriteLine($"Total matching entries: {result.Count}");
    }


}