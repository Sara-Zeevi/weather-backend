using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Weather.Gateway.Models;
using Weather.Gateway.Services;

namespace Weather.Gateway.Controllers;

/// <summary>
/// Provides endpoints for retrieving current weather and weather logs.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IWeatherGatewayService _weatherService;
    private readonly IWeatherLogService _logService;

    public WeatherController(
        IWeatherGatewayService weatherService,
        IWeatherLogService logService)
    {
        _weatherService = weatherService;
        _logService = logService;
    }

    [HttpGet("now")]
    public async Task<IActionResult> GetWeatherNow([FromQuery] string city)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            return BadRequest("City name is required.");
        }

        var weather = await _weatherService.GetNowAsync(city);
        _logService.AddEntry(new WeatherLogEntry
        {
            City = city,
            WeatherData = weather,
            Timestamp = DateTime.UtcNow
        });

        return Ok(weather);
    }

    [HttpGet("logs")]
    public IActionResult GetWeatherLogs([FromQuery] int count = 10)
    {
        var logs = _logService.GetLastEntries(count);
        return Ok(logs);
    }
}
