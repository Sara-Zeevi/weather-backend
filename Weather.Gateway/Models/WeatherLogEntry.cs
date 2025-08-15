using System;

namespace Weather.Gateway.Models;

/// <summary>
/// Represents a log entry for weather data.
/// </summary>
public class WeatherLogEntry
{
    /// <summary>
    /// The city name.
    /// </summary>
    public string City { get; set; } = default!;

    /// <summary>
    /// The timestamp of the log entry.
    /// </summary>
    public DateTimeOffset Timestamp { get; set; }

    /// <summary>
    /// The weather data associated with this log entry.
    /// </summary>
    public WeatherNowDto WeatherData { get; set; } = default!;
}