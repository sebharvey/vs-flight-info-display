using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using VsFlightInfoDisplay.Functions.Api;
using VsFlightInfoDisplay.Functions.Functions;
using VsFlightInfoDisplay.Functions.Service;
using Xunit;

namespace VsFlightInfoDisplay.Tests;

public sealed class FlightInfoFunctionTests
{
    private sealed class StubService : IFlightInfoService
    {
        private readonly IReadOnlyList<Flight>? _flights;

        public StubService(IReadOnlyList<Flight>? flights) => _flights = flights;

        public DateOnly? RequestedDate { get; private set; }

        public Task<IReadOnlyList<Flight>?> FindFlightByDateAsync(DateOnly outboundDate)
        {
            RequestedDate = outboundDate;
            return Task.FromResult(_flights);
        }
    }

    private static FlightInfoFunction CreateFunction(IFlightInfoService service) =>
        new(service, NullLogger<FlightInfoFunction>.Instance);

    private static HttpRequest CreateRequest() => new DefaultHttpContext().Request;

    [Fact]
    public async Task GetResults_ReturnsOkWithFlightsWhenPresent()
    {
        var flights = new List<Flight>
        {
            new(new TimeOnly(9, 0), "Antigua", "ANU", "VS033", new[] { DayOfWeek.Tuesday }),
        };
        var service = new StubService(flights);

        var result = await CreateFunction(service).GetResults(CreateRequest(), "2026-07-21");

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(flights, ok.Value);
    }

    [Fact]
    public async Task GetResults_UsesTheSuppliedDateNotToday()
    {
        var service = new StubService(new List<Flight>());

        await CreateFunction(service).GetResults(CreateRequest(), "2026-07-21");

        Assert.Equal(new DateOnly(2026, 7, 21), service.RequestedDate);
    }

    [Fact]
    public async Task GetResults_ReturnsNoContentWhenServiceReturnsNull()
    {
        var service = new StubService(null);

        var result = await CreateFunction(service).GetResults(CreateRequest(), "2026-07-21");

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task GetResults_ReturnsBadRequestForInvalidDate()
    {
        var service = new StubService(null);

        var result = await CreateFunction(service).GetResults(CreateRequest(), "not-a-date");

        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Null(service.RequestedDate);
    }

    [Fact]
    public async Task GetResults_SetsNoCacheHeader()
    {
        var service = new StubService(new List<Flight>());
        var request = CreateRequest();

        await CreateFunction(service).GetResults(request, "2026-07-21");

        Assert.Equal("no-cache", request.HttpContext.Response.Headers.CacheControl);
    }
}
