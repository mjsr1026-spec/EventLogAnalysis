

LogFileManager fileManager = new LogFileManager();

List<LogEvent> events = fileManager.ReadLogFile("C:\\C#\\MyProject\\EventLogAnalysis\\Data\\events.txt");

     LogAnalyzer analyzer = new LogAnalyzer(events);
 
        Console.WriteLine("EVENT LOG ANALYSIS");
        Console.WriteLine("==================");

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("1. View all log entries");
            Console.WriteLine("2. Filter by level");
            Console.WriteLine("3. Filter by source");
            Console.WriteLine("4. Search message");
            Console.WriteLine("5. Sort by source");
            Console.WriteLine("6. View statistics");
            Console.WriteLine("7. Generate report");
            Console.WriteLine("8. Exit");

            Console.Write("Choose an option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    analyzer.GetAllLogs();
                    break;

                case "2":
                    Console.Write("Enter level (INFO/WARNING/ERROR): ");
                    string level = Console.ReadLine() ?? "";
                    analyzer.FilterByLevel(events, level);
                    break;

                case "3":
                    Console.Write("Enter source (Inventory/Checkout/Payments): ");
                    string source = Console.ReadLine() ?? "";
                    analyzer.FilterBySource(events, source);
                    break;

                case "4":
                    Console.Write("Enter search keyword: ");
                    string keyword = Console.ReadLine() ?? "";
                    analyzer.SearchByMessage(events, keyword);
                    break;

                case "5":
                    analyzer.SortBySource(events);
                    break;

                case "6":
                    Console.WriteLine(analyzer.GetStatistics());
                    break;

                case "7":
                    string report = analyzer.GetStatistics();

                    fileManager.WriteReport("report.txt", report);
                    break;

                case "8":
                    running = false;
                    Console.WriteLine("Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
