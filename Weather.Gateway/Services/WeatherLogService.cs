using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Weather.Gateway.Models;
using Weather.Gateway.Services;

namespace Weather.Gateway.Services;

/// <summary>
/// Interface for the WeatherLogService.
/// </summary>
/// <summary>
/// Thread-safe service for managing weather log entries.
/// </summary>
public class WeatherLogService : IWeatherLogService
{
    private const int MaxLogEntries = 500;
    private readonly ConcurrentQueue<WeatherLogEntry> _logQueue = new();
    private readonly object _trimLock = new();

    /// <inheritdoc />
    public void AddEntry(WeatherLogEntry entry)
    {
        _logQueue.Enqueue(entry);
        TrimQueue();
    }

    /// <inheritdoc />
    public IEnumerable<WeatherLogEntry> GetLastEntries(int count)
    {
        var logs = _logQueue.ToList();
        logs.Reverse();
        return logs.Take(count);
    }

    private void TrimQueue()
    {
        lock (_trimLock)
        {
            while (_logQueue.Count > MaxLogEntries && _logQueue.TryDequeue(out _)) { }
        }
    }
}

/// <summary>
/// Controller for weather-related operations.
/// </summary>
public class WeatherController : ControllerBase
{
    private readonly IWeatherGatewayService _weatherService;
    private readonly IWeatherLogService _logService;

    public WeatherController(IWeatherGatewayService weatherService, IWeatherLogService logService)
    {
        _weatherService = weatherService;
        _logService = logService;
    }
}