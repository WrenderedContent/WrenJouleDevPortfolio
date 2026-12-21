using AspirePortfolio.Server.Models.FrozenPizzaSim_EF;
using Microsoft.EntityFrameworkCore;

namespace AspirePortfolio.Server.Services;

public sealed class PizzaSimulatorWorker(IDbContextFactory<PizzaSimDbContext> _dbFactory) : BackgroundService
{
    private DateTime _lastViewerUtc = DateTime.MinValue;

    // Endpoints call this one-liner to keep the simulator awake
    public void RecordViewerActivity() => _lastViewerUtc = DateTime.UtcNow;

    public static readonly int PeriodicTimerSeconds = 3;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // 1. Run catch-up once when the server boots up
        await RunTickAsync(stoppingToken);

        // 2. Tick every 3 seconds, but only do work if someone is actively viewing
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(PeriodicTimerSeconds));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            if ((DateTime.UtcNow - _lastViewerUtc).TotalSeconds <= 30)
            {
                await RunTickAsync(stoppingToken);
            }
        }
    }

    private async Task RunTickAsync(CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        // Strip fractional seconds
        now = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second, DateTimeKind.Utc);

        // Connect
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var state = await db.SimulatorState.FirstOrDefaultAsync(s => s.Id == 1, ct);

        if (state is null)
        {
            // Never connected. Log the "last simulated time" and quit until we get to the next
            // time point in a couple seconds
            db.SimulatorState.Add(new SimulatorState { Id = 1, LastSimulatedUtc = now });
            await db.SaveChangesAsync(ct);
            return;
        }

        // Cap offline catch-up to 7 days
        var start = (now - state.LastSimulatedUtc).TotalDays > 7
            ? now.AddDays(-7)
            : state.LastSimulatedUtc;

        if (now <= start) return;
        bool wasCatchUp = (now - start).TotalSeconds > PeriodicTimerSeconds * 5;    // We've been inactive, make sure to clean up old stuff
        DateTime? oldestTelemetryEntry = await db.TelemetryHistory5Min.MinAsync(r => (DateTime?)r.BucketStartUtc, ct);
        oldestTelemetryEntry ??= DateTime.MaxValue;

        // Step in 5-minute chunks if catching up, or one step if live
        var cursor = start;
        while (cursor < now)
        {
            var next = (now - cursor).TotalMinutes > 5 ? cursor.AddMinutes(5) : now;
            var writeRaw = (now - next).TotalMinutes <= 15;

            await SimulateStepAsync(db, cursor, next, isLive: (now - next).TotalMinutes <= 15, ct);
            cursor = next;
        }

        state.LastSimulatedUtc = now;

        // Clean up old rows at the end of any catch-up pass (or if active constantly, telemetry history exceeds desired length plus some)
        // This helps keep the database load small
        var historyCutoff = now.AddDays(-7).AddMinutes(-15);
        if (wasCatchUp || oldestTelemetryEntry < historyCutoff)
        {
            // Keep raw data for up to 2 hours
            await db.TelemetryRaw.Where(r => r.RecordedAtUtc < now.AddHours(-2)).ExecuteDeleteAsync(ct);

            // Keep extended data no longer than the history cutoff
            await db.TelemetryHistory5Min.Where(r => r.BucketStartUtc < historyCutoff).ExecuteDeleteAsync(ct);
            await db.MachineStatusEvents.Where(r => r.EndedAtUtc != null && r.EndedAtUtc < historyCutoff).ExecuteDeleteAsync(ct);
            await db.MaterialTransactions.Where(r => r.RecordedAtUtc <  historyCutoff).ExecuteDeleteAsync(ct); 
        }

        await db.SaveChangesAsync(ct);
    }

    private static Task SimulateStepAsync(PizzaSimDbContext db, DateTime from, DateTime to, bool isLive, CancellationToken ct)
    {
        // Your machine, tool, cold-storage, and material updates go here
        return Task.CompletedTask;
    }
}
