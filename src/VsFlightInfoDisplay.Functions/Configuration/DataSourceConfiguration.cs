using System.ComponentModel.DataAnnotations;

namespace VsFlightInfoDisplay.Functions.Configuration;

/// <summary>
/// The data source configuration.
///
/// Port of com.virginholidays.backend.test.configuration.DataSourceConfiguration.
/// Bound from the "BackendTest:DataSource" configuration section.
/// </summary>
public sealed class DataSourceConfiguration
{
    /// <summary>
    /// The location of the CSV file holding the flight data, relative to the
    /// application base directory (or an absolute path).
    /// </summary>
    [Required(AllowEmptyStrings = false)]
    public string CsvLocation { get; set; } = "flights.csv";
}
