using System.Globalization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using VsFlightInfoDisplay.Functions.Service;

namespace VsFlightInfoDisplay.Functions.Functions;

/// <summary>
/// The FlightInfoFunction.
///
/// Isolated-worker Azure Function port of
/// com.virginholidays.backend.test.resource.FlightInfoResource.
///
/// Exposed at GET /back-end-test/{date}/results (the "back-end-test" route
/// prefix is configured in host.json, mirroring the original Spring
/// server.servlet.context-path).
/// </summary>
public sealed class FlightInfoFunction
{
    private const string DateFormat = "yyyy-MM-dd";

    private readonly IFlightInfoService _flightInfoService;
    private readonly ILogger<FlightInfoFunction> _logger;

    /// <summary>
    /// The constructor.
    /// </summary>
    /// <param name="flightInfoService">The flight info service.</param>
    /// <param name="logger">The logger.</param>
    public FlightInfoFunction(IFlightInfoService flightInfoService, ILogger<FlightInfoFunction> logger)
    {
        _flightInfoService = flightInfoService;
        _logger = logger;
    }

    /// <summary>
    /// Returns the flights operating on the chosen date, in chronological order.
    /// </summary>
    /// <param name="request">The HTTP request.</param>
    /// <param name="date">The chosen date, in ISO yyyy-MM-dd format.</param>
    /// <returns>
    /// 200 with the flights for the day, 204 when there are none, or 400 when
    /// the supplied date is not a valid ISO date.
    /// </returns>
    [Function("GetResults")]
    public async Task<IActionResult> GetResults(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "{date}/results")] HttpRequest request,
        string date)
    {
        // Prevent caching, mirroring the original resource's CacheControl.noCache().
        request.HttpContext.Response.Headers.CacheControl = "no-cache";

        // Resolves the original resource bug: honour the supplied "date" path
        // variable instead of always using the current date.
        if (!DateOnly.TryParseExact(date, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var outboundDate))
        {
            _logger.LogWarning("Received invalid date {Date}", date);
            return new BadRequestObjectResult($"Invalid date '{date}'. Expected ISO format {DateFormat}.");
        }

        var results = await _flightInfoService.FindFlightByDateAsync(outboundDate).ConfigureAwait(false);

        if (results is null || results.Count == 0)
        {
            return new NoContentResult();
        }

        return new OkObjectResult(results);
    }
}
