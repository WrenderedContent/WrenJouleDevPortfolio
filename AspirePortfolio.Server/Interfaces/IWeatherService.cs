using AspirePortfolio.Server.Models;

namespace AspirePortfolio.Server.Interfaces;

public interface IWeatherService
{
    public Task<ForecastSummaryDto> GetWeatherReportAsync(string zipCode, int days, bool celsius, CancellationToken ct);
}
