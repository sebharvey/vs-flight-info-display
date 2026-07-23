# VS Flight Info Display

A .NET 8 **isolated-worker Azure Function** port of the Virgin Atlantic
[`back-end-test`](https://github.com/virginatlanticdevelopment/back-end-test)
coding challenge (originally a Java / Spring Boot application).

Given a date, the API returns the Virgin Atlantic flights scheduled for that
day of the week, in chronological order. The flight data is loaded from a CSV
file so it can be replaced without touching code.

## Endpoint

```
GET /back-end-test/{date}/results
```

- `{date}` — the outbound date in ISO format `yyyy-MM-dd`.
- **200 OK** — a JSON array of flights operating that day, ordered by departure time.
- **204 No Content** — no flights operate on that day.
- **400 Bad Request** — `{date}` is not a valid ISO date.

The `back-end-test` route prefix (configured in `host.json`) mirrors the
original Spring `server.servlet.context-path`.

### Example response

```json
[
  {
    "departureTime": "09:00",
    "destination": "Antigua",
    "iata": "ANU",
    "flightNo": "VS033",
    "days": ["Tuesday"]
  }
]
```

## Project layout

The structure mirrors the original Java packages one-to-one:

| .NET | Original Java | Responsibility |
| --- | --- | --- |
| `Api/Flight.cs` | `api/Flight.java` | The flight record (departure time serialised as `HH:mm`). |
| `Configuration/DataSourceConfiguration.cs` | `configuration/DataSourceConfiguration.java` | Binds the CSV location from configuration. |
| `Repository/FlightInfoRepository.cs` | `repository/FlightInfoRepositoryImpl.java` | Loads and parses the CSV into `Flight` records. |
| `Service/FlightInfoService.cs` | `service/FlightInfoServiceImpl.java` | Filters flights by the chosen date and sorts them. |
| `Functions/FlightInfoFunction.cs` | `resource/FlightInfoResource.java` | HTTP trigger (the "resource" / controller). |
| `Program.cs` | `BackEndTestApplication.java` | Host bootstrap and dependency injection. |

## Changes made while porting (the original `FIXME`s)

The Java challenge deliberately ships with two defects. Both are resolved here:

1. **`FlightInfoServiceImpl` — `// FIXME - applicant to complete`.**
   The original returned *every* flight. `FlightInfoService.FindFlightByDateAsync`
   now keeps only the flights that operate on the requested date's day of the
   week and returns them ordered by departure time.

2. **`FlightInfoResource` bug.** The original ignored the `date` path variable
   and always called `findFlightByDate(LocalDate.now())`.
   `FlightInfoFunction.GetResults` parses the supplied `{date}` and passes it
   through, returning `400` for an invalid date.

## Running locally

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download) and the
[Azure Functions Core Tools v4](https://learn.microsoft.com/azure/azure-functions/functions-run-local).

```bash
dotnet build
cd src/VsFlightInfoDisplay.Functions
func start
```

Then, for example:

```bash
# 2026-07-21 is a Tuesday
curl http://localhost:7071/back-end-test/2026-07-21/results
```

## Tests

```bash
dotnet test
```

xUnit tests cover CSV parsing (`FlightInfoRepository`), date filtering and
chronological ordering (`FlightInfoService`), and the HTTP trigger's status
codes and date handling (`FlightInfoFunction`).

## Configuration

The CSV location is read from the `BackendTest:DataSource:CsvLocation`
configuration key (defaulting to `flights.csv`, which is copied to the output
directory on build). For local runs it is set in `local.settings.json`; in
Azure, set the app setting `BackendTest__DataSource__CsvLocation`.
