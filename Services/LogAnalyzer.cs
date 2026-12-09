public class LogAnalyzer
{
    public List<LogEvent> FilterByLevel(List<LogEvent> events, string Level)
    {
        return events
            .Where (log => log.Level == Level.ToUpper())
            .ToList();
    }

    /*
    public List<LogEvent> FilterBySource(List<LogEvent> events, string source)
    {
        return events
            .Where(log => log.Source == source)
            .ToList();
    }
    */


}