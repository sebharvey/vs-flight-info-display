using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace VsFlightInfoDisplay.Functions.Api;

/// <summary>
/// Serialises a <see cref="TimeOnly"/> using the HH:mm pattern, mirroring the
/// Jackson <c>@JsonFormat(pattern = "HH:mm")</c> annotation on the original
/// Java <c>Flight</c> record.
/// </summary>
public sealed class TimeOnlyHourMinuteConverter : JsonConverter<TimeOnly>
{
    private const string Format = "HH:mm";

    public override TimeOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        return TimeOnly.ParseExact(value!, Format, CultureInfo.InvariantCulture);
    }

    public override void Write(Utf8JsonWriter writer, TimeOnly value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
    }
}
