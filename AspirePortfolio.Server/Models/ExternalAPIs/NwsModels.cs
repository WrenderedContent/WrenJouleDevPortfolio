using System.Text.Json.Serialization;

namespace AspirePortfolio.Server.Models.ExternalAPIs;

// NWS /points/{lat},{lon} Response
public record NwsPointsResponse(
    [property: JsonPropertyName("properties")] NwsPointsProperties Properties
);

public record NwsPointsProperties(
    [property: JsonPropertyName("forecast")] string ForecastUrl
);

// NWS /gridpoints/.../forecast Response
public record NwsForecastResponse(
    [property: JsonPropertyName("properties")] NwsForecastProperties Properties
);

public record NwsForecastProperties(
    [property: JsonPropertyName("periods")] List<NwsForecastPeriod> Periods
);

public record NwsForecastPeriod(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("temperature")] int Temperature,
    [property: JsonPropertyName("temperatureUnit")] string TemperatureUnit,
    [property: JsonPropertyName("shortForecast")] string ShortForecast,
    [property: JsonPropertyName("detailedForecast")] string DetailedForecast,
    [property: JsonPropertyName("icon")] string Icon
);