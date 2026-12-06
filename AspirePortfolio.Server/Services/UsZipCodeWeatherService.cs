using AspirePortfolio.Server.Interfaces;
using AspirePortfolio.Server.Models;
using AspirePortfolio.Server.Models.ExternalAPIs;
using Microsoft.Extensions.Caching.Memory;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Emit;
using System.Text.Json;

namespace AspirePortfolio.Server.Services;

public class UsZipCodeWeatherService(IHttpClientFactory httpClientFactory, IMemoryCache cache) : IWeatherService
{
    public async Task<ForecastSummaryDto> GetWeatherReportAsync(string zipCode, int days, bool useCelsius, CancellationToken ct)
    {
        var cacheKey = $"nws_forecast_{zipCode}_{days}_{(useCelsius ? 1 : 0)}";

        if (cache.TryGetValue(cacheKey, out ForecastSummaryDto? cached) && cached is not null)
        {
            return cached with { Source = "MemoryCache" };
        }

        // Step 1: Convert Zip Code to Latitude / Longitude
        var zipClient = httpClientFactory.CreateClient("ZipClient");
        var zipData = await zipClient.GetFromJsonAsync<ZippopotamResponse>($"us/{zipCode}", ct);
        var place = zipData?.Places.FirstOrDefault()
            ?? throw new ApplicationException($"Could not identify the coordinates associated with US postal code {zipCode}");

        // NWS requires max 4 decimal places on coordinates
        var lat = Math.Round(double.Parse(place.Latitude), 4);
        var lon = Math.Round(double.Parse(place.Longitude), 4);

        // Step 2: Get NWS Gridpoint Forecast URL
        var nwsClient = httpClientFactory.CreateClient("NwsClient");
        var pointsData = await nwsClient.GetFromJsonAsync<NwsPointsResponse>($"points/{lat},{lon}", ct);
        var forecastUrl = pointsData?.Properties.ForecastUrl;

        if (string.IsNullOrEmpty(forecastUrl)) throw new ApplicationException($"Could not identify the NWS forecast URL for the latitude and longitude ({lat}, {lon}) at US postal code {zipCode}");

        // Step 3: Fetch Forecast Periods & Take First 10 (5 Days: Day + Night)
        if (useCelsius) forecastUrl += "?units=si";
        var forecastData = await nwsClient.GetFromJsonAsync<NwsForecastResponse>(forecastUrl, ct);
        if (forecastData?.Properties.Periods is null) throw new ApplicationException($"There was no NWS forecast data for US postal code {zipCode}");

        var periods = forecastData.Properties.Periods   // In 12-Hour Segments
            .Take(days * 2)
            .Select(p => new ForecastPeriodDto(
                p.Name,
                p.Temperature,
                LongTempUnit(p.TemperatureUnit),
                p.ShortForecast,
                p.DetailedForecast,
                p.Icon)).ToList();

        var result = new ForecastSummaryDto(
            zipCode,
            LocationName: $"{place.PlaceName}, {place.StateAbbreviation}",
            Source: "NWS Live API",
            FetchedAt: DateTimeOffset.UtcNow,
            periods);

        // Cache for 15 minutes
        cache.Set(cacheKey, result, TimeSpan.FromMinutes(15));

        return result;
    }

    private static string LongTempUnit(string shortUnit)
    {
        return shortUnit.ToUpper() switch
        {
            "F" => "Fahrenheit",
            "C" => "Celsius",
            _ => shortUnit
        };
    }
}
