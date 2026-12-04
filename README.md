# Melon100Sharp

A C#/.NET application that collects the Melon Top 100 hourly chart, stores historical rankings in SQLite, and uses OpenAI to answer questions about chart history.

This project is a C# rewrite of an earlier Python implementation, with the goal of building a more complete .NET application around the collected chart data.

## Current Features

- Retrieves the Melon Top 100 hourly chart from Melon's mobile API
- Deserializes JSON responses into strongly typed C# models
- Stores songs and historical rankings in SQLite
- Prevents duplicate chart records
- Logs collection activity and errors
- Runs automatically on an hourly schedule using Windows Task Scheduler
- Preserves historical chart data collected by the original Python application
- Queries historical chart data using date ranges and ranking thresholds
- Analyzes artist performance across collected chart snapshots
- Uses OpenAI's Responses API to answer natural-language questions about collected chart data
- Supports AI function calling to retrieve collection statistics, chart entries, historical rankings, and artist performance reports

## Technology

- C#
- .NET 10
- `HttpClient`
- `System.Text.Json`
- SQLite
- `Microsoft.Data.Sqlite`
- OpenAI .NET SDK
- OpenAI Responses API
- Windows Task Scheduler

## Architecture

The application is a console application with separate responsibilities for chart collection, API access, database operations, logging, historical queries, and AI-powered analysis.

```text
Melon100Sharp
     |
     +---- Collector
     |        |
     |        v
     |    MelonClient
     |        |
     |        v
     |    Melon Chart API
     |
     +---- Database
     |        |
     |        v
     |      SQLite
     |
     +---- CollectorLogger
     |        |
     |        v
     |    collector.log
     |
     +---- ChartQueries
     |        |
     |        v
     |      SQLite
     |
     +---- MelonAnalyst
              |
              v
        OpenAI Responses API
              |
              v
         Function Calling
              |
              v
         ChartQueries
```

## Database

The SQLite database contains two tables:

### Songs

Stores the current information for each song.

- `song_id`
- `title`
- `artists`

### ChartHistory

Stores a song's ranking at each collected chart time.

- `song_id`
- `chart_time`
- `rank`

The combination of `song_id` and `chart_time` uniquely identifies a chart record, allowing repeated collection of the same chart to be safely ignored.

## Historical Analysis

The application provides a query layer for accessing collected chart data.

Available queries include:

- **Collection Information:** Returns the number of unique songs, historical rankings, chart snapshots, and the date range covered by the database.
- **Chart Entries:** Identifies songs entering a specified ranking threshold during a date range, such as songs entering the Top 10.
- **Chart History:** Retrieves historical chart rankings across a specified date range.
- **Artist Performance:** Analyzes an artist's chart performance over a date range, including distinct songs, best peak rank, total chart appearances, Top 5 appearances, Top 10 appearances, and an individual performance breakdown for each song.

Artist performance metrics are calculated from collected chart snapshots. Appearances represent individual song placements in those snapshots, rather than continuous time spent at a ranking.

Artist searches are case-insensitive and support partial name matching, including names with Korean aliases.

These queries are also available to the AI analysis layer through OpenAI function calling. The model can select the appropriate query based on a natural-language question, while the application executes the underlying database operations.

## Running Locally

From the project directory:

```powershell
dotnet run
```

By default, the application:

1. Initializes the SQLite database if necessary.
2. Requests the current Melon Top 100 chart.
3. Saves the chart data.
4. Writes collection results to `collector.log`.

### AI Analysis Mode

To ask questions about collected chart history:

```powershell
dotnet run -- --ask
```

The application requires an `OPENAI_API_KEY` environment variable for AI analysis.

The AI analysis layer uses the OpenAI Responses API with `gpt-5.4-mini` and exposes read-only database queries through four function tools:

- `get_collection_info`
- `get_chart_entries`
- `get_chart_history`
- `get_artist_performance`

The model uses these tools to retrieve actual data from the local SQLite database rather than generating chart statistics from its own knowledge.

The API key is accessed locally through the environment and is not included in the application source.

## Scheduled Collection

The collector is scheduled through Windows Task Scheduler to run hourly.

The scheduled task executes the compiled .NET application through `dotnet.exe` and uses the project directory as its working directory.

Collection runs by default when no command-line arguments are supplied.