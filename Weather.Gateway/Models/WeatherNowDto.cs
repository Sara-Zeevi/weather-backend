using System;

namespace Weather.Gateway.Models;

/// <summary>
/// Represents the current weather conditions for a city.
/// </summary>
public class WeatherNowDto
{
    /// <summary>
    /// The city name.
    /// </summary>
    public string City { get; set; } = default!;

    /// <summary>
    /// The temperature in Celsius.
    /// </summary>
    public double TempC { get; set; }

    /// <summary>
    /// The humidity percentage.
    /// </summary>
    public int HumidityPercent { get; set; }

    /// <summary>
    /// The wind speed in kilometers per hour.
    /// </summary>
    public double WindKph { get; set; }

    /// <summary>
    /// The weather description.
    /// </summary>
    public string Description { get; set; } = default!;

    /// <summary>
    /// The UTC time when the observation was made.
    /// </summary>
    public DateTimeOffset ObservedAtUtc { get; set; }
}