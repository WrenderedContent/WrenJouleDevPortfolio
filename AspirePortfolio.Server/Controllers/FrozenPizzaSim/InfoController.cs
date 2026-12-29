using AspirePortfolio.Server.Models.FrozenPizzaSim_DTO;
using AspirePortfolio.Server.Models.FrozenPizzaSim_EF;
using AspirePortfolio.Server.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AspirePortfolio.Server.Controllers.FrozenPizzaSim;

/// <summary>
/// This controller just gets live info and returns it
/// </summary>
[ApiController]
[Route("simulator/[Controller]")]
public class InfoController(PizzaSimulatorWorker worker, IDbContextFactory<PizzaSimDbContext> _dbFactory) : ControllerBase
{
    [HttpGet("workcells")]
    public async Task<ActionResult<List<Workcell>>> GetWorkcellsAsync(CancellationToken ct)
    {
        worker.RecordViewerActivity();

        var telemetryCutoffUtc = DateTime.UtcNow.AddMinutes(-2);

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var machines = await db.Machines
            .Include(m => m.CurrentTool)
            .Include(m => m.StatusEvents.Where(s => s.EndedAtUtc == null))
            .Include(m => m.RawTelemetry.Where(t => t.RecordedAtUtc > telemetryCutoffUtc))
            .ToListAsync(ct);

        var workcells = machines.GroupByWorkcell().ToList();
        return Ok(workcells);
    }
}
