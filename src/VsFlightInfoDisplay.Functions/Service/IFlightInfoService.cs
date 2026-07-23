using VsFlightInfoDisplay.Functions.Api;

namespace VsFlightInfoDisplay.Functions.Service;

/// <summary>
/// The FlightInfoService.
///
/// Port of com.virginholidays.backend.test.service.FlightInfoService.
/// </summary>
public interface IFlightInfoService
{
    /// <summary>
    /// Finds flights for any date.
    /// </summary>
    /// <param name="outboundDate">The outbound departure date.</param>
    /// <returns>
    /// The flights operating on that date, in chronological order, or
    /// <c>null</c> when there are no flights for the date.
    /// </returns>
    Task<IReadOnlyList<Flight>?> FindFlightByDateAsync(DateOnly outboundDate);
}
