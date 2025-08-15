using Polly;
using Polly.Retry;
using System.Net.Http.Json;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using Weather.Gateway.Models;

namespace Weather.Gateway.Services;

public class WeatherGatewayService : IWeatherGatewayService
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly ILogger<WeatherGatewayService> _logger;
    private readonly AsyncRetryPolicy _retryPolicy;
    private readonly string _apiKey;
    private readonly string _apiUrl;
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(2);

    public WeatherGatewayService(
        HttpClient httpClient,
        IMemoryCache cache,
        ILogger<WeatherGatewayService> logger,
        IConfiguration configuration)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        if (configuration == null) throw new ArgumentNullException(nameof(configuration));

        _apiKey = configuration["OpenWeather:ApiKey"] ?? throw new InvalidOperationException("OpenWeather:ApiKey is not configured.");
        _apiUrl = configuration["OpenWeather:BaseUrl"] + "weather?q={0}&appid={1}&units=metric";

        _retryPolicy = Policy
            .Handle<HttpRequestException>()
            .Or<TaskCanceledException>()
            .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(2));
    }

    public async Task<WeatherNowDto> GetNowAsync(string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("City must be provided.", nameof(city));

        var cacheKey = $"weather_now_{city.ToLowerInvariant()}";
        if (_cache.TryGetValue(cacheKey, out WeatherNowDto? cachedWeather) && cachedWeather is not null)
        {
            return cachedWeather;
        }

        var url = string.Format(_apiUrl, Uri.EscapeDataString(city), _apiKey);

        var response = await _retryPolicy.ExecuteAsync(async () =>
        {
            var httpResponse = await _httpClient.GetAsync(url);
            httpResponse.EnsureSuccessStatusCode();
            return await httpResponse.Content.ReadFromJsonAsync<OpenWeatherResponse>();
        });

        if (response is null)
            throw new InvalidOperationException("Failed to retrieve weather data.");

        var weatherNow = new WeatherNowDto
        {
            City = response.Name,
            TempC = response.Main.Temp,
            HumidityPercent = response.Main.Humidity,
            WindKph = response.Wind.Speed * 3.6,
            Description = response.Weather.FirstOrDefault()?.Description ?? "N/A",
            ObservedAtUtc = DateTimeOffset.FromUnixTimeSeconds(response.Dt)
        };

        _cache.Set(cacheKey, weatherNow, CacheDuration);
        return weatherNow;
    }

    private class OpenWeatherResponse
    {
        public string Name { get; set; } = string.Empty;
        public MainInfo Main { get; set; } = new();
        public List<WeatherInfo> Weather { get; set; } = new();
        public WindInfo Wind { get; set; } = new();
        public long Dt { get; set; }
    }

    private class MainInfo { public double Temp { get; set; } public int Humidity { get; set; } }
    private class WeatherInfo { public string Description { get; set; } = string.Empty; }
    private class WindInfo { public double Speed { get; set; } }
}
