

LogFileManager fileManager = new LogFileManager();

List<LogEvent> events = fileManager.ReadLogFile("C:\\C#\\MyProject\\EventLogAnalysis\\Data\\events.txt");

        Console.WriteLine();
        Console.WriteLine("Log Events:");
        Console.WriteLine("-------------");

    foreach (LogEvent log in events)
    {
        
        Console.WriteLine($"Level: {log.Level}");
        Console.WriteLine($"Source: {log.Source}");
        Console.WriteLine($"Message: {log.Message}");
        Console.WriteLine();
    }

    Console.WriteLine($"Total Log Events: {events.Count}");


LogAnalyzer analyzer = new LogAnalyzer();

List<LogEvent> warningLogs = analyzer.FilterByLevel(events, "WARNING");

        Console.WriteLine();
        Console.WriteLine("Warning Log Event:");
        Console.WriteLine("-------------");

    foreach (LogEvent log in warningLogs)
    {
        
        Console.WriteLine($"Source: {log.Source}");
        Console.WriteLine($"Message: {log.Message}");
        Console.WriteLine();
    }
        Console.WriteLine($"Total Warnings: {warningLogs.Count}");


List<LogEvent> paymentsLogs = analyzer.FilterBySource(events, "Payments");

        Console.WriteLine();
        Console.WriteLine("Payments Log Event:");
        Console.WriteLine("-------------");

    foreach (LogEvent log in paymentsLogs)
    {
        
        Console.WriteLine($"Level: {log.Level}");
        Console.WriteLine($"Message: {log.Message}");
        Console.WriteLine();
    }
        Console.WriteLine($"Total Payments Logs: {paymentsLogs.Count}");


List<LogEvent> sortedByLevel = analyzer.SortByLevel(events);

        Console.WriteLine();
        Console.WriteLine("Sorted Log Events by Level:");
        Console.WriteLine("-------------");

    foreach (LogEvent log in sortedByLevel)
    {
        
        Console.WriteLine($"Level: {log.Level}");
        Console.WriteLine($"Source: {log.Source}");
        Console.WriteLine($"Message: {log.Message}");
        Console.WriteLine();
    }
        Console.WriteLine($"Total Log Events: {sortedByLevel.Count}");

List<LogEvent> sortedBySource = analyzer.SortBySource(events);

        Console.WriteLine();
        Console.WriteLine("Sorted Log Events by Source:");
        Console.WriteLine("-------------");

    foreach (LogEvent log in sortedBySource)
    {
        
        Console.WriteLine($"Level: {log.Level}");
        Console.WriteLine($"Source: {log.Source}");
        Console.WriteLine($"Message: {log.Message}");
        Console.WriteLine();
    }
        Console.WriteLine($"Total Log Events: {sortedBySource.Count}");

List<LogEvent> searchResults = analyzer.SearchByMessage(events, "payment");

        Console.WriteLine();
        Console.WriteLine("Search results by Message:");
        Console.WriteLine("-------------");

    foreach (LogEvent log in searchResults)
    {
        Console.WriteLine($"Message: {log.Message}");
        Console.WriteLine();
    }
        Console.WriteLine($"Total search results: {searchResults.Count}");
