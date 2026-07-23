using VsFlightInfoDisplay.Functions.Api;
using VsFlightInfoDisplay.Functions.Repository;

namespace VsFlightInfoDisplay.Functions.Service;

/// <summary>
/// The service implementation of <see cref="IFlightInfoService"/>.
///
/// Port of com.virginholidays.backend.test.service.FlightInfoServiceImpl.
/// </summary>
public sealed class FlightInfoService : IFlightInfoService
{
    private readonly IFlightInfoRepository _flightInfoRepository;

    /// <summary>
    /// The constructor.
    /// </summary>
    /// <param name="flightInfoRepository">The flight info repository.</param>
    public FlightInfoService(IFlightInfoRepository flightInfoRepository)
    {
        _flightInfoRepository = flightInfoRepository;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Flight>?> FindFlightByDateAsync(DateOnly outboundDate)
    {
        // Resolves the original "FIXME - applicant to complete": rather than
        // returning every flight, keep only those that operate on the chosen
        // date's day of the week and return them in chronological order.
        var allFlights = await _flightInfoRepository.FindAllAsync().ConfigureAwait(false);

        if (allFlights is null)
        {
            return null;
        }

        var dayOfWeek = outboundDate.DayOfWeek;

        var flightsForDay = allFlights
            .Where(flight => flight.Days.Contains(dayOfWeek))
            .OrderBy(flight => flight.DepartureTime)
            .ToList();

        return flightsForDay.Count > 0 ? flightsForDay : null;
    }
}
