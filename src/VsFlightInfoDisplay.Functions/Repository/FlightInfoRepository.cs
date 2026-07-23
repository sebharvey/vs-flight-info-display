using System.Globalization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using VsFlightInfoDisplay.Functions.Api;
using VsFlightInfoDisplay.Functions.Configuration;

namespace VsFlightInfoDisplay.Functions.Repository;

/// <summary>
/// The implementation of <see cref="IFlightInfoRepository"/>.
///
/// Port of com.virginholidays.backend.test.repository.FlightInfoRepositoryImpl.
/// Loads the flight data from a CSV file and maps each row to a <see cref="Flight"/>.
/// </summary>
public sealed class FlightInfoRepository : IFlightInfoRepository
{
    // CSV column layout (mirrors the original Java index-based switch):
    //   0: departure time, 1: destination, 2: iata, 3: flight no,
    //   4: Sunday, 5: Monday, 6: Tuesday, 7: Wednesday, 8: Thursday, 9: Friday, 10: Saturday
    private static readonly IReadOnlyDictionary<int, DayOfWeek> DayColumns = new Dictionary<int, DayOfWeek>
    {
        [4] = DayOfWeek.Sunday,
        [5] = DayOfWeek.Monday,
        [6] = DayOfWeek.Tuesday,
        [7] = DayOfWeek.Wednesday,
        [8] = DayOfWeek.Thursday,
        [9] = DayOfWeek.Friday,
        [10] = DayOfWeek.Saturday,
    };

    private readonly ILogger<FlightInfoRepository> _logger;
    private readonly DataSourceConfiguration _dataSourceConfiguration;

    /// <summary>
    /// The constructor.
    /// </summary>
    /// <param name="dataSourceConfiguration">The data source configuration.</param>
    /// <param name="logger">The logger.</param>
    public FlightInfoRepository(
        IOptions<DataSourceConfiguration> dataSourceConfiguration,
        ILogger<FlightInfoRepository> logger)
    {
        _dataSourceConfiguration = dataSourceConfiguration.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Flight>?> FindAllAsync()
    {
        _logger.LogInformation("Loading flight information");

        var path = ResolveCsvPath(_dataSourceConfiguration.CsvLocation);

        if (!File.Exists(path))
        {
            _logger.LogError("Could not locate flight data at {Path}", path);
            throw new FileNotFoundException("Could not locate flight data", path);
        }

        try
        {
            var lines = await File.ReadAllLinesAsync(path).ConfigureAwait(false);

            // Skip the header row and map the remaining lines to flights.
            var flights = lines
                .Skip(1)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(MapFlight)
                .ToList();

            return flights;
        }
        catch (IOException e)
        {
            _logger.LogError(e, "Could not retrieve flight data");
            throw;
        }
    }

    /// <summary>
    /// Maps a single CSV line to a <see cref="Flight"/> record.
    /// </summary>
    /// <param name="line">The CSV line.</param>
    /// <returns>The mapped flight.</returns>
    private static Flight MapFlight(string line)
    {
        var tokens = line.Split(',');

        var elements = new List<string>();
        var days = new List<DayOfWeek>();

        for (var index = 0; index < tokens.Length; index++)
        {
            var token = tokens[index];

            if (string.IsNullOrWhiteSpace(token))
            {
                continue;
            }

            if (DayColumns.TryGetValue(index, out var dayOfWeek))
            {
                days.Add(dayOfWeek);
            }
            else
            {
                elements.Add(token.Trim());
            }
        }

        var departureTime = TimeOnly.ParseExact(elements[0], "HH:mm", CultureInfo.InvariantCulture);

        return new Flight(departureTime, elements[1], elements[2], elements[3], days);
    }

    /// <summary>
    /// Resolves the configured CSV location to an absolute path, treating a
    /// relative location as being relative to the application base directory.
    /// </summary>
    private static string ResolveCsvPath(string csvLocation)
    {
        return Path.IsPathRooted(csvLocation)
            ? csvLocation
            : Path.Combine(AppContext.BaseDirectory, csvLocation);
    }
}
