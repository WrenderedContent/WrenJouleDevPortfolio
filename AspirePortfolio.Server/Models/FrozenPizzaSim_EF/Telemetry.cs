using System.ComponentModel.DataAnnotations.Schema;

namespace AspirePortfolio.Server.Models.FrozenPizzaSim_EF;

public class SimulatorState
{
    public int Id { get; set; } = 1;
    public DateTime LastSimulatedUtc { get; set; }
}

/// <summary>
/// Very short term retention
/// </summary>
public class TelemetryRaw
{
    public long Id { get; set; }
    public int MachineId { get; set; }
    public Machine Machine { get; set; } = null!;

    public int? ToolId { get; set; }
    public Tool? Tool { get; set; }

    public DateTime RecordedAtUtc { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal CycleTimeSec { get; set; }
    public int PiecesPerCycle { get; set; }
    public int GoodPieces { get; set; }
    public int ScrapPieces { get; set; }
}

/// <summary>
/// Longer term retention
/// </summary>
public class TelemetryHistory5Min
{
    // Composite PK: (MachineId, BucketStartUtc)
    public DateTime BucketStartUtc { get; set; }
    public int MachineId { get; set; }
    public Machine Machine { get; set; } = null!;

    public int? ToolId { get; set; }
    public Tool? Tool { get; set; }

    public int SampleCount { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal AvgCycleTimeSec { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal AvgPiecesPerCycle { get; set; }

    public int TargetPiecesPerCycle { get; set; }
    public int TotalGoodPieces { get; set; }
    public int TotalScrapPieces { get; set; }
    public int InProductionSec { get; set; }
}