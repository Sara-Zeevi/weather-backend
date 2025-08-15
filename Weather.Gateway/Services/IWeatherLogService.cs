using System.Collections.Generic;
using Weather.Gateway.Models;

namespace Weather.Gateway.Services;

/// <summary>
/// Service interface for managing weather log entries.
/// </summary>
public interface IWeatherLogService
{
    /// <summary>
    /// Adds a new weather log entry.
    /// </summary>
    /// <param name="entry">The weather log entry to add.</param>
    void AddEntry(WeatherLogEntry entry);

    /// <summary>
    /// Gets the last <paramref name="count"/> weather log entries (most recent first).
    /// </summary>
    /// <param name="count">The number of entries to retrieve.</param>
    /// <returns>The last <paramref name="count"/> weather log entries.</returns>
    IEnumerable<WeatherLogEntry> GetLastEntries(int count);
}