using AspirePortfolio.Server.Interfaces;
using AspirePortfolio.Server.Models;

namespace AspirePortfolio.Server.Services;

public class MockWeatherService : IWeatherService
{
    private readonly string[] summaries = ["Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"];

    public async Task<ForecastSummaryDto> GetWeatherReportAsync(string zipCode, int days, bool useCelsius, CancellationToken ct)
    {
        List<ForecastPeriodDto> periods = new List<ForecastPeriodDto>();
        for (var index = 1; index <= days; index++)
        {
            ct.ThrowIfCancellationRequested();
            var c = Random.Shared.Next(-20, 55);
            var f = (int)Math.Round((c * 9.0 / 5) + 32);
            var forecast = new ForecastPeriodDto
            (
                $"Day {index}",
                useCelsius ? c : f,
                useCelsius ? "C" : "F",
                summaries[Random.Shared.Next(summaries.Length)],
                "Detailed forecast not available for mock weather service",
                "icon"

            );

            periods.Add(forecast);
        }

        return new ForecastSummaryDto(zipCode, "Wren City", "Mock Service", DateTime.Now, periods);
    }
}
