public class LogAnalyzer
{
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


}