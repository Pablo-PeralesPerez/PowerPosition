# Power Position

A .NET Worker Service application that retrieves electricity trade data, aggregates hourly power positions and exports the results to CSV files.

## Features

- Integration with the provided AXPO PowerService library.
- Asynchronous power trade retrieval.
- Hourly volume aggregation across multiple trades.
- Europe/London timezone handling, including Daylight Saving Time transitions.
- CSV report generation with configurable output directory.
- Configurable periodic extraction through application settings.
- Structured logging and dependency injection.
- Unit tests covering aggregation, CSV generation and application orchestration.

## Configuration

Application settings can be configured in `appsettings.json`:

```json
{
  "CsvSettings": {
    "OutputDirectory": "Output"
  },
  "SchedulerSettings": {
    "IntervalMinutes": 5
  }
}
```

The application performs an initial extraction on startup and continues executing at the configured interval.

## Running the application

Build the solution:

```bash
dotnet build
```

Run the application:

```bash
dotnet run --project PowerPosition
```

Run the tests:

```bash
dotnet test
```

Generated CSV reports are saved in the configured output directory.

## Technologies

- C#
- .NET Worker Service
- Dependency Injection
- Microsoft.Extensions.Logging
- xUnit
