# Event Log Analysis

A .NET console application for reading, filtering, searching, sorting, and reporting event log entries.

## Requirements

- Windows
- .NET 10 SDK

## Getting Started

From the project directory, run:

```powershell
dotnet run
```

The application opens an interactive menu with options to view and analyze the log entries in `Data/events.txt`.

## Menu Options

1. View all log entries
2. Filter entries by level
3. Filter entries by source
4. Search entries by message
5. Sort entries by source
6. View summary statistics
7. Generate `report.txt`
8. Exit the application

## Log File Format

Each line in `Data/events.txt` uses the pipe-delimited format:

```text
LEVEL|SOURCE|MESSAGE
```

Supported levels are `INFO`, `WARNING`, and `ERROR`. Invalid lines, unknown levels, and incomplete entries are ignored.

Example:

```text
ERROR|Payments|Payment request failed
```

The default log path is configured in `Program.cs`. If the project is moved or the log file is stored elsewhere, update the path in `Program.cs`.

## Generated Report

Selecting menu option 7 creates `report.txt` in the application's current working directory. The report contains:

- Total entry count
- INFO entry count
- WARNING entry count
- ERROR entry count
- Whether an ERROR entry exists

## Project Structure

```text
EventLogAnalysis/
├── Data/
│   └── events.txt
├── Models/
│   └── LogEvent.cs
├── Services/
│   ├── LogAnalyzer.cs
│   └── LogFileManager.cs
├── Program.cs
├── EventLogAnalysis.csproj
└── README.md
```
