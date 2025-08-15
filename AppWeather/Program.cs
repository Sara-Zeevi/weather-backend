using System.Collections.Concurrent;
using Weather.Gateway.Models;
using Weather.Gateway.Services;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddMemoryCache(); // IMemoryCache
builder.Services.AddSingleton<ConcurrentQueue<WeatherLogEntry>>(); // תור ללוגים
builder.Services.AddScoped<IWeatherGatewayService, WeatherGatewayService>();
builder.Services.AddSingleton<IWeatherLogService, WeatherLogService>();

builder.Services.AddHttpClient<IWeatherGatewayService, WeatherGatewayService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers(); // חשוב מאוד – בלי זה ה-Controller לא יזוהה

app.Run();
