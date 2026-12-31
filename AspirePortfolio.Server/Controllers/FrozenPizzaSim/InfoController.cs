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

        // Get last moment before most recent 5-minute cutoff
        var now = DateTime.UtcNow;
        var last5MinCutoff = new DateTime(now.Year, now.Month, now.Day, now.Hour, (int)(now.Minute / 5) * 5, 0, DateTimeKind.Utc);
        var historyCutoff = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Utc);

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var machines = await db.Machines
            .AsSplitQuery() // Performance boost
            .Include(m => m.CurrentTool)
            .Include(m => m.StatusEvents                            // Include active status event(s) - there should only be one.
                .Where(s => s.EndedAtUtc == null))
            .Include(m => m.RawTelemetry                            // Include raw data after last 5-minute bucket
                .Where(t => t.RecordedAtUtc > last5MinCutoff))
            .Include(m => m.History5Min                             // Include all history for today, up till last 5-minute bucket
                .Where(h => h.BucketStartUtc > historyCutoff && h.BucketStartUtc <= last5MinCutoff))
            .ToListAsync(ct);

        var dto = machines.Select(m => m.ConvertToMachine());
        var workcells = dto.GroupByWorkcell().ToList();
        return Ok(workcells);
    }
}
