

LogFileManager fileManager = new LogFileManager();

List<LogEvent> events = fileManager.ReadLogFile("C:\\C#\\MyProject\\EventLogAnalysis\\Data\\events.txt");

LogAnalyzer analyzer = new LogAnalyzer();

List<LogEvent> warningLogs = analyzer.FilterByLevel(events, "WARNING");

    foreach (LogEvent log in warningLogs)
    {
        Console.WriteLine();
        Console.WriteLine("Warning Log Event:");
        Console.WriteLine("-------------");
        Console.WriteLine($"Source: {log.Source}");
        Console.WriteLine($"Message: {log.Message}");
        Console.WriteLine();
    }
        Console.WriteLine($"Total Warnings: {warningLogs.Count}");

    foreach (LogEvent log in events)
    {
        Console.WriteLine();
        Console.WriteLine("Log Event:");
        Console.WriteLine("-------------");
        Console.WriteLine($"Level: {log.Level}");
        Console.WriteLine($"Source: {log.Source}");
        Console.WriteLine($"Message: {log.Message}");
        Console.WriteLine();
    }

    Console.WriteLine($"Total Log Events: {events.Count}");


