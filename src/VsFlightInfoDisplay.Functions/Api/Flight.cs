using System.Text.Json.Serialization;

namespace VsFlightInfoDisplay.Functions.Api;

/// <summary>
/// The flight record.
///
/// Port of com.virginholidays.backend.test.api.Flight
/// </summary>
/// <param name="DepartureTime">The scheduled departure time (serialised as HH:mm).</param>
/// <param name="Destination">The destination name.</param>
/// <param name="Iata">The destination IATA airport code.</param>
/// <param name="FlightNo">The flight number.</param>
/// <param name="Days">The days of the week on which the flight operates.</param>
public sealed record Flight(
    [property: JsonPropertyName("departureTime")]
    [property: JsonConverter(typeof(TimeOnlyHourMinuteConverter))]
    TimeOnly DepartureTime,

    [property: JsonPropertyName("destination")]
    string Destination,

    [property: JsonPropertyName("iata")]
    string Iata,

    [property: JsonPropertyName("flightNo")]
    string FlightNo,

    [property: JsonPropertyName("days")]
    IReadOnlyList<DayOfWeek> Days);
