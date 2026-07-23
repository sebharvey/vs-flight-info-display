using VsFlightInfoDisplay.Functions.Api;

namespace VsFlightInfoDisplay.Functions.Repository;

/// <summary>
/// The FlightInfoRepository.
///
/// Port of com.virginholidays.backend.test.repository.FlightInfoRepository.
/// </summary>
public interface IFlightInfoRepository
{
    /// <summary>
    /// Finds all the flights available.
    /// </summary>
    /// <returns>All the flights, or <c>null</c> if none could be sourced.</returns>
    Task<IReadOnlyList<Flight>?> FindAllAsync();
}
