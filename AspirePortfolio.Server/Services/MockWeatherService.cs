using AspirePortfolio.Server.Interfaces;
using AspirePortfolio.Server.Models;

namespace AspirePortfolio.Server.Services;

public class MockWeatherService : IWeatherService
{
    private readonly string[] summaries = ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

    public async Task<WeatherForecast[]> GetWeatherReportAsync(int days, CancellationToken ct)
    {
        if (days is < 1 or > 10) throw new ArgumentOutOfRangeException(nameof(days), "Number of days requested must be between 1 and 10");

        List<WeatherForecast> result = new List<WeatherForecast>();
        for (var index = 1; index <= days; index++)
        {
            ct.ThrowIfCancellationRequested();
            var forecast = new WeatherForecast
            (
                DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                Random.Shared.Next(-20, 55),
                summaries[Random.Shared.Next(summaries.Length)]
            );

            result.Add(forecast);
        }

        return result.ToArray();
    }
}
