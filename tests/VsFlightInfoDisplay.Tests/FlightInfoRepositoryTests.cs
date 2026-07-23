using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using VsFlightInfoDisplay.Functions.Configuration;
using VsFlightInfoDisplay.Functions.Repository;
using Xunit;

namespace VsFlightInfoDisplay.Tests;

public sealed class FlightInfoRepositoryTests : IDisposable
{
    private readonly string _csvPath;

    public FlightInfoRepositoryTests()
    {
        _csvPath = Path.Combine(Path.GetTempPath(), $"flights-{Guid.NewGuid():N}.csv");
        File.WriteAllText(_csvPath, string.Join(Environment.NewLine,
            "Departure Time,Destination,IATA,Flight No,Sunday,Monday,Tuesday,Wednesday,Thursday,Friday,Saturday",
            "09:00,Antigua,ANU,VS033,,,x,,,,",
            "10:00,Antigua,ANU,VS033,,,,,x,,x",
            "11:05,Barbados,BGI,VS029,x,x,x,x,x,x,x"));
    }

    private FlightInfoRepository CreateRepository()
    {
        var options = Options.Create(new DataSourceConfiguration { CsvLocation = _csvPath });
        return new FlightInfoRepository(options, NullLogger<FlightInfoRepository>.Instance);
    }

    [Fact]
    public async Task FindAllAsync_SkipsHeaderAndMapsEveryRow()
    {
        var flights = await CreateRepository().FindAllAsync();

        Assert.NotNull(flights);
        Assert.Equal(3, flights!.Count);
    }

    [Fact]
    public async Task FindAllAsync_MapsColumnsToTheCorrectProperties()
    {
        var flights = await CreateRepository().FindAllAsync();

        var antigua = flights!.First();
        Assert.Equal(new TimeOnly(9, 0), antigua.DepartureTime);
        Assert.Equal("Antigua", antigua.Destination);
        Assert.Equal("ANU", antigua.Iata);
        Assert.Equal("VS033", antigua.FlightNo);
        Assert.Equal(new[] { DayOfWeek.Tuesday }, antigua.Days);
    }

    [Fact]
    public async Task FindAllAsync_MapsMultipleOperatingDays()
    {
        var flights = await CreateRepository().FindAllAsync();

        var secondFlight = flights![1];
        Assert.Equal(new[] { DayOfWeek.Thursday, DayOfWeek.Saturday }, secondFlight.Days);
    }

    [Fact]
    public async Task FindAllAsync_MapsAllSevenDays()
    {
        var flights = await CreateRepository().FindAllAsync();

        var barbados = flights![2];
        Assert.Equal(new[]
        {
            DayOfWeek.Sunday,
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday,
            DayOfWeek.Saturday,
        }, barbados.Days);
    }

    [Fact]
    public async Task FindAllAsync_ThrowsWhenCsvIsMissing()
    {
        var options = Options.Create(new DataSourceConfiguration { CsvLocation = "does-not-exist.csv" });
        var repository = new FlightInfoRepository(options, NullLogger<FlightInfoRepository>.Instance);

        await Assert.ThrowsAsync<FileNotFoundException>(() => repository.FindAllAsync());
    }

    public void Dispose()
    {
        if (File.Exists(_csvPath))
        {
            File.Delete(_csvPath);
        }
    }
}
