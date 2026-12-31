using AspirePortfolio.Server.Models.FrozenPizzaSim_DTO;
using AspirePortfolio.Server.Models.FrozenPizzaSim_EF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using static System.Net.Mime.MediaTypeNames;

namespace AspirePortfolio.Server.Services;

public sealed class PizzaSimulatorWorker(IDbContextFactory<PizzaSimDbContext> _dbFactory) : BackgroundService
{
    private DateTime _lastViewerUtc = DateTime.MinValue;
    private readonly SemaphoreSlim _tickLock = new(1, 1);   // PREVENT MULTIPLE USERS FROM ACCESSING THIS SIMULTANEOUSLY

    // Endpoints call this one-liner to keep the simulator awake
    public void RecordViewerActivity() => _lastViewerUtc = DateTime.UtcNow;

    public static readonly int PeriodicTimerSeconds = 3;

    private DateTime _lastCleanupCheckUtc = DateTime.MinValue;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // 1. Run catch-up once when the server boots up
        await RunTickWithSemaphoreLockAsync(stoppingToken);

        // 2. Tick every 3 seconds, but only do work if someone is actively viewing
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(PeriodicTimerSeconds));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            if ((DateTime.UtcNow - _lastViewerUtc).TotalSeconds <= 30)
            {
                await RunTickWithSemaphoreLockAsync(stoppingToken);
            }
        }
    }

    private async Task RunTickWithSemaphoreLockAsync(CancellationToken ct)
    {
        // Previous update tick is still running!
        if (!await _tickLock.WaitAsync(0, ct))
        {
            return;
        }

        try
        {
            await RunTickAsync(ct);
        }
        finally
        {
            _tickLock.Release();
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

        // Load machines, with their currently equipped tool data (once per run)
        var machines = await db.Machines
            .Include(m => m.CurrentTool)
            .ToListAsync(ct);

        if (machines.Count == 0) return;

        // Load all tools and "live" statuses once so we can swap tools in memory without extra DB queries
        var allTools = await db.Tools
            .Include(t => t.AssignedMachine)
            .ToListAsync(ct);

        var openStatusEvents = await db.MachineStatusEvents
            .Where(e => e.EndedAtUtc == null)
            .ToListAsync(ct);

        var firstBucketStart = new DateTime(start.Year, start.Month, start.Day, start.Hour, (int)(start.Minute / 5) * 5, 0, start.Kind);
        var existingBuckets = await db.TelemetryHistory5Min
            .Where(b => b.BucketStartUtc >= firstBucketStart)
            .ToListAsync(ct);

        bool wasCatchUp = (now - start).TotalSeconds > PeriodicTimerSeconds * 5;    // We've been inactive, make sure to back-fill and clean up old stuff

        // Step in 5-minute chunks if catching up, or one step if live
        var cursor = start;
        while (cursor < now)
        {
            var next = (now - cursor).TotalMinutes > 5 ? cursor.AddMinutes(5) : now;
            bool isLive = (now - cursor).TotalSeconds <= PeriodicTimerSeconds * 2;

            await SimulateStepAsync(db, existingBuckets,
                machines, allTools, openStatusEvents,
                cursor, next, isLive, ct);

            state.LastSimulatedUtc = next;
            cursor = next;
        }

        // This should be implied, but doesn't hurt.
        state.LastSimulatedUtc = now;

        // Clean up old rows at the end of any catch-up pass (or if active constantly, telemetry history exceeds desired length plus some)
        // This helps keep the database load small
        if (wasCatchUp || (now - _lastCleanupCheckUtc).TotalMinutes >= 15)
        {
            _lastCleanupCheckUtc = now;
            var historyCutoff = now.AddDays(-7).AddMinutes(-15);

            // Keep raw data for up to 2 hours
            await db.TelemetryRaw.Where(r => r.RecordedAtUtc < now.AddHours(-2)).ExecuteDeleteAsync(ct);

            // Keep extended data no longer than the history cutoff
            await db.TelemetryHistory5Min.Where(r => r.BucketStartUtc < historyCutoff).ExecuteDeleteAsync(ct);
            await db.MachineStatusEvents.Where(r => r.EndedAtUtc != null && r.EndedAtUtc < historyCutoff).ExecuteDeleteAsync(ct);
            await db.MaterialTransactions.Where(r => r.RecordedAtUtc <  historyCutoff).ExecuteDeleteAsync(ct); 
        }

        await db.SaveChangesAsync(ct);
    }

    private static async Task SimulateStepAsync(PizzaSimDbContext db, List<TelemetryHistory5Min> existingBuckets,
        List<Machine> machines, List<Tool> allTools, List<MachineStatusEvent> openStatusEvents,
        DateTime from, DateTime to, bool isLive, CancellationToken ct)
    {
        var elapsed = (to - from).TotalSeconds;
        if (elapsed <= 0) return;

        // 5-minute bucket timestamp for rollups
        var bucketStart = new DateTime(from.Year, from.Month, from.Day, from.Hour, (int)(from.Minute / 5.0) * 5, 0, DateTimeKind.Utc);

        foreach (var machine in machines)
        {
            // Get next status
            var currentStatus = openStatusEvents.LastOrDefault(e => e.MachineId == machine.MachineId);
            string nextStatus = GetNextStatusByProbability(currentStatus?.Status, elapsed);

            // Update timestamp for current status event (if present) and then add a new event
            if (currentStatus?.Status != nextStatus)
            {
                // Remove from in-memory list of open status events
                if (currentStatus is not null)
                {
                    currentStatus.EndedAtUtc = to;
                    openStatusEvents.Remove(currentStatus);
                }

                // Add the next open status event
                var nextStatusEvent = new MachineStatusEvent
                {
                    MachineId = machine.MachineId,
                    Status = nextStatus,
                    StartedAtUtc = to,
                    EndedAtUtc = null       // Implied, but for better understanding: this is what defines an "open status event"
                };

                // Add it to the database and to the in-memory list of open events
                db.MachineStatusEvents.Add(nextStatusEvent);
                openStatusEvents.Add(nextStatusEvent);
            }

            // Tool partitioning: make sure a tool is assigned; occasionally swap tools.
            var compatibleTools = allTools.Where(t => t.MachineType == machine.MachineType);
            var availableTools = compatibleTools.Where(t => t.AssignedMachine is null).ToList();

            if (availableTools.Count > 0)
            {
                bool needsTool = machine.CurrentToolId is null;

                // Chance of tool changeover simulation is higher if the current tool has low partitioning
                var missingCavitation = machine.CurrentTool is null ? 0
                    : (double)(machine.CurrentTool.TargetPiecesPerCycle - machine.CurrentTool.PartitioningCount) / machine.CurrentTool.TargetPiecesPerCycle;

                bool randomSwap = (nextStatus == Workcell.RunningStatusName)
                    && Random.Shared.NextDouble() < Math.Max(missingCavitation, Math.Min(0.15, .003 * elapsed));

                if (needsTool || randomSwap)
                {
                    var chosenTool = availableTools.ElementAt(Random.Shared.Next(availableTools.Count));

                    // Clear assignment for the old tool
                    machine.CurrentTool?.AssignedMachine = null;

                    // Assignments for the new tool
                    chosenTool.AssignedMachine = machine;
                    machine.CurrentToolId = chosenTool.ToolId;
                    machine.CurrentTool = chosenTool;

                    // 60% chance the tool has been repaired with all partitioning
                    if (Random.Shared.NextDouble() < 0.6)
                    {
                        chosenTool.PartitioningCount = chosenTool.TargetPiecesPerCycle;
                    }
                }
            }

            // 3. GOOD & SCRAPPED PARTS (Only produced while Running)
            int goodParts = 0;
            int scrappedParts = 0;
            decimal actualCycleTime = 0;
            int cavities = 1;

            if (nextStatus == Workcell.RunningStatusName)
            {
                // Apply a slight jitter to the actual cycle time
                var targetCycle = machine.TargetCycleTimeSec <= 0 ? (decimal)0.6 : machine.TargetCycleTimeSec;  // Protect against bad seed data
                double jitter = 0.9 + (Random.Shared.NextDouble() * 0.2);
                actualCycleTime = targetCycle * (decimal)jitter;

                // 5% chance of degrading the partitioning of the tool
                cavities = machine.CurrentTool?.PartitioningCount ?? 1;
                if (Random.Shared.NextDouble() < 0.05)
                {
                    var blocked = Random.Shared.Next(1, 3);
                    cavities = Math.Max(1, cavities - blocked);

                    // Also update the current partitioning of the tool
                    machine.CurrentTool?.PartitioningCount = cavities;
                }

                // Actual cycle time shouldn't be zero at this point, but safeguard against it anyway
                var cycles = actualCycleTime == 0 ? 0 : elapsed / (double)actualCycleTime;
                int totalPieces = (int)Math.Round(cycles * cavities);

                if (totalPieces > 0)
                {
                    // ~4% average scrap rate with minor variance
                    double scrapRate = 0.02 + (Random.Shared.NextDouble() * 0.04);
                    scrappedParts = (int)Math.Round(totalPieces * scrapRate);
                    goodParts = Math.Max(0, totalPieces - scrappedParts);
                }
            }

            // 4. WRITE TELEMETRY (Raw for live/recent + 5-min rollup bucket)
            if (isLive)
            {
                db.TelemetryRaw.Add(new TelemetryRaw
                {
                    MachineId = machine.MachineId,
                    ToolId = machine.CurrentToolId,
                    RecordedAtUtc = to,
                    Status = nextStatus,
                    GoodPieces = goodParts,
                    ScrapPieces = scrappedParts,
                    PiecesPerCycle = cavities,
                    CycleTimeSec = actualCycleTime
                });

                // Update the machine current cycle time and status
                machine.CurrentCycleTimeSec = actualCycleTime;
            }

            var bucket = existingBuckets.FirstOrDefault(b => b.MachineId == machine.MachineId && b.BucketStartUtc == bucketStart);
            if (bucket is null)
            {
                bucket = new TelemetryHistory5Min
                {
                    MachineId = machine.MachineId,
                    BucketStartUtc = bucketStart,
                    SampleCount = 1,
                    TotalGoodPieces = goodParts,
                    TotalScrapPieces = scrappedParts,
                    // TODO: Add remaining telemetry roll up
                    
                };
                existingBuckets.Add(bucket);
                db.TelemetryHistory5Min.Add(bucket);
            }
            else
            {
                bucket.SampleCount += 1;
                bucket.TotalGoodPieces += goodParts;
                bucket.TotalScrapPieces += scrappedParts;
            }
        }
    }

    private static string GetNextStatusByProbability(string? currentStatus, double elapsedSeconds)
    {
        // Probability scaled by elapsed time
        // Approx. 2% chance per 3s tick to change state while running; 15% chance per 3s tick to recover from downtime
        currentStatus ??= Workcell.RunningStatusName;
        var nextStatus = currentStatus;

        if (currentStatus == Workcell.RunningStatusName)
        {
            // Scale probability gently so 5-min catch-up chunks don't over-trigger
            double faultChance = Math.Min(0.25, 0.006 * elapsedSeconds);
            if (Random.Shared.NextDouble() < faultChance)
            {
                nextStatus = Random.Shared.NextDouble() < 0.75 ? Workcell.IdleStatusName : Workcell.FaultStatusName;
            }
        }
        else
        {
            double recoverChance = Math.Min(0.85, 0.05 * elapsedSeconds);
            if (Random.Shared.NextDouble() < recoverChance)
            {
                nextStatus = Workcell.RunningStatusName;
            }
        }

        return nextStatus;
    } 
}
