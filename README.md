# Melon100Sharp

A C#/.NET application that collects the Melon Top 100 hourly chart and stores historical rankings in SQLite.

This project is a C# rewrite of an earlier Python implementation, with the goal of building a more complete .NET application around the collected chart data.

## Current Features

- Retrieves the Melon Top 100 hourly chart from Melon's mobile API
- Deserializes the JSON response into strongly typed C# models
- Stores songs and chart history in SQLite
- Prevents duplicate chart records
- Logs collection activity and errors
- Runs automatically on an hourly schedule using Windows Task Scheduler
- Preserves historical chart data collected by the original Python application

## Technology

- C#
- .NET 10
- `HttpClient`
- `System.Text.Json`
- SQLite
- `Microsoft.Data.Sqlite`
- Windows Task Scheduler

## Architecture

The current application is a small console application with separate responsibilities for API access, database operations, logging, and JSON models.

```text
Windows Task Scheduler
        |
        v
Melon100Sharp
        |
        +---- MelonClient
        |        |
        |        v
        |    Melon Chart API
        |
        +---- Database
        |        |
        |        v
        |    SQLite
        |
        +---- CollectorLogger
                 |
                 v
            collector.log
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

## Running Locally

From the project directory:

```powershell
dotnet run
```

The application will:

1. Initialize the SQLite database if necessary.
2. Request the current Melon Top 100 chart.
3. Save the chart data.
4. Write collection results to `collector.log`.

## Scheduled Collection

The collector is currently scheduled through Windows Task Scheduler to run hourly.

The scheduled task executes the compiled .NET application through `dotnet.exe` and uses the project directory as its working directory.

## Project Status

The basic collector is complete and running successfully.

Future development may include querying the collected chart history, exposing the data through an API, adding an AI-powered query layer, and eventually deploying parts of the application to Azure.