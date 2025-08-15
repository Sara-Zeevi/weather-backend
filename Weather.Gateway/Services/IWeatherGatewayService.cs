using Weather.Gateway.Models;

namespace Weather.Gateway.Services;

/// <summary>
/// Service interface for retrieving current weather data.
/// </summary>
public interface IWeatherGatewayService
{
    /// <summary>
    /// Gets the current weather for the specified city.
    /// </summary>
    /// <param name="city">The city name.</param>
    /// <returns>The current weather data.</returns>
    Task<WeatherNowDto> GetNowAsync(string city);
}