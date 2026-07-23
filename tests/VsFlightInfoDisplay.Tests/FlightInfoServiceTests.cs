using VsFlightInfoDisplay.Functions.Api;
using VsFlightInfoDisplay.Functions.Repository;
using VsFlightInfoDisplay.Functions.Service;
using Xunit;

namespace VsFlightInfoDisplay.Tests;

public sealed class FlightInfoServiceTests
{
    private sealed class StubRepository : IFlightInfoRepository
    {
        private readonly IReadOnlyList<Flight>? _flights;

        public StubRepository(IReadOnlyList<Flight>? flights) => _flights = flights;

        public Task<IReadOnlyList<Flight>?> FindAllAsync() => Task.FromResult(_flights);
    }

    private static readonly IReadOnlyList<Flight> SampleFlights = new List<Flight>
    {
        new(new TimeOnly(15, 35), "Las Vegas", "LAS", "VS044", new[] { DayOfWeek.Tuesday, DayOfWeek.Wednesday }),
        new(new TimeOnly(9, 0), "Antigua", "ANU", "VS033", new[] { DayOfWeek.Tuesday }),
        new(new TimeOnly(11, 5), "Barbados", "BGI", "VS029", new[] { DayOfWeek.Wednesday }),
    };

    [Fact]
    public async Task FindFlightByDateAsync_ReturnsOnlyFlightsForThatDayOfWeek()
    {
        var service = new FlightInfoService(new StubRepository(SampleFlights));

        // 2026-07-22 is a Wednesday.
        var results = await service.FindFlightByDateAsync(new DateOnly(2026, 7, 22));

        Assert.NotNull(results);
        Assert.All(results!, flight => Assert.Contains(DayOfWeek.Wednesday, flight.Days));
        Assert.Equal(new[] { "VS044", "VS029" }.OrderBy(x => x), results!.Select(f => f.FlightNo).OrderBy(x => x));
    }

    [Fact]
    public async Task FindFlightByDateAsync_ReturnsFlightsInChronologicalOrder()
    {
        var service = new FlightInfoService(new StubRepository(SampleFlights));

        // 2026-07-21 is a Tuesday: VS044 (15:35) and VS033 (09:00).
        var results = await service.FindFlightByDateAsync(new DateOnly(2026, 7, 21));

        Assert.NotNull(results);
        Assert.Equal(new[] { new TimeOnly(9, 0), new TimeOnly(15, 35) }, results!.Select(f => f.DepartureTime));
    }

    [Fact]
    public async Task FindFlightByDateAsync_ReturnsNullWhenNoFlightsOperateThatDay()
    {
        var service = new FlightInfoService(new StubRepository(SampleFlights));

        // 2026-07-20 is a Monday: no sample flight operates.
        var results = await service.FindFlightByDateAsync(new DateOnly(2026, 7, 20));

        Assert.Null(results);
    }

    [Fact]
    public async Task FindFlightByDateAsync_ReturnsNullWhenRepositoryHasNoData()
    {
        var service = new FlightInfoService(new StubRepository(null));

        var results = await service.FindFlightByDateAsync(new DateOnly(2026, 7, 22));

        Assert.Null(results);
    }
}
