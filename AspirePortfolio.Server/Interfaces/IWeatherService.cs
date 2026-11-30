using AspirePortfolio.Server.Models;

namespace AspirePortfolio.Server.Interfaces;

public interface IWeatherService
{
    public Task<WeatherForecast[]> GetWeatherReportAsync(int days, CancellationToken ct);
}
