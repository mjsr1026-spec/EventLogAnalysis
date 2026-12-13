public class LogFileManager
{
    public List<LogEvent> ReadLogFile(string filepath)
    {
        List<LogEvent> events = new List<LogEvent>();

        if (!File.Exists(filepath))
        {
            Console.WriteLine();
            Console.WriteLine("File not found.");
            return events;
        }

        string[] lines = File.ReadAllLines(filepath);

        foreach (string line in lines)
        {
            string [] parts = line.Split('|');

            string level = parts[0].Trim().ToUpper();

            if (level != "INFO" && level != "WARNING" && level != "ERROR")
            {
                continue;
            }

            if (parts.Length != 3)
            {
                continue;

            }

            if (string.IsNullOrWhiteSpace(parts[0]) || 
                string.IsNullOrWhiteSpace(parts[1]) || 
                string.IsNullOrWhiteSpace(parts[2]))
            {
                continue;
            }
        

            LogEvent log = new LogEvent();

            log.Level = level;
            log.Source = parts[1].Trim();
            log.Message = parts[2].Trim();

            events.Add(log);
            
        }

        return events;

    }
    public void WriteReport(string filePath, string report)
    {
        File.WriteAllText(filePath, report);

        Console.WriteLine("Report generated successfully.");
    }

}