using AspirePortfolio.Server.Models.FrozenPizzaSim_EF;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspirePortfolio.Server.Controllers.FrozenPizzaSim;

[ApiController]
[Route("simulator/[controller]")]
public class CheckController(IDbContextFactory<PizzaSimDbContext> _dbFactory) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<bool>> CheckDatabaseConnectionAsync(CancellationToken ct)
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);
            bool canConnect = await db.Database.CanConnectAsync(ct);
            return Ok(canConnect);
        }
        catch
        {
            return Ok(false);
        }
    }
}
