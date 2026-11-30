using AspirePortfolio.Server.Interfaces;
using AspirePortfolio.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspirePortfolio.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController(IWeatherService _weatherService) : Controller
{
    [HttpGet("5day")]
    public async Task<ActionResult<WeatherForecast[]>> GetFiveDayForecastAsync(CancellationToken ct)
    {
        return await _weatherService.GetWeatherReportAsync(5, ct);
    }
}
