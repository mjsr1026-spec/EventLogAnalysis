public class LogAnalyzer
{
    public List<LogEvent> FilterByLevel(List<LogEvent> events, string Level)
    {
        return events
            .Where (log => log.Level == Level.ToUpper())
            .ToList();
    }


}