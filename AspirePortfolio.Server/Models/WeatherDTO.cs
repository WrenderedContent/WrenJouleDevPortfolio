namespace AspirePortfolio.Server.Models;

public record ForecastSummaryDto(
    string ZipCode,
    string LocationName,
    string Source, // "Cache" or "NWS Live"
    DateTimeOffset FetchedAt,
    List<ForecastPeriodDto> Periods
);

public record ForecastPeriodDto(
    string Name,            // e.g., "Tonight", "Sunday", "Sunday Night"
    int Temperature,
    string TemperatureUnit, // "F"
    string ShortForecast,   // e.g., "Mostly Sunny"
    string DetailedForecast,
    string IconUrl
);
