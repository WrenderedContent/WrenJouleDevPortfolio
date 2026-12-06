using AspirePortfolio.Server.Interfaces;
using AspirePortfolio.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspirePortfolio.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController(IWeatherService _weatherService) : Controller
{
    [HttpGet("{zip}/{days}")]
    public async Task<ActionResult<ForecastSummaryDto>> GetFiveDayForecastAsync([FromRoute] string zip, [FromRoute] int days, [FromQuery] bool useCelsius, CancellationToken ct)
    {
        if (days is < 1 or > 10) return BadRequest("Number of days requested must be between 1 and 10");
        if (!int.TryParse(zip, out _)) return BadRequest("Poorly formatted zip code: Expected a 5-digit number");
        if (zip.Length != 5) return BadRequest("Poorly formatted zip code: Expected exactly 5 digits");

        return await _weatherService.GetWeatherReportAsync(zip, 5, useCelsius, ct);
    }
}
