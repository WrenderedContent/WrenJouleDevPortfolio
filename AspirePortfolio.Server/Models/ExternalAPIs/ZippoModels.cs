using System.Text.Json.Serialization;

namespace AspirePortfolio.Server.Models.ExternalAPIs;

// 1. Zippopotam.us Response
public record ZippopotamResponse(
    [property: JsonPropertyName("post code")] string PostCode,
    [property: JsonPropertyName("places")] List<ZipPlace> Places
);

public record ZipPlace(
    [property: JsonPropertyName("place name")] string PlaceName,
    [property: JsonPropertyName("state abbreviation")] string StateAbbreviation,
    [property: JsonPropertyName("latitude")] string Latitude,
    [property: JsonPropertyName("longitude")] string Longitude
);