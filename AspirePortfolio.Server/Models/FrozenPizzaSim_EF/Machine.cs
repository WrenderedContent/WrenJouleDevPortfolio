using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspirePortfolio.Server.Models.FrozenPizzaSim_EF;

public class Machine
{
    public int MachineId { get; set; }
    [MaxLength(30)] public string MachineCode { get; set; } = string.Empty;
    [MaxLength(30)] public string MachineType { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal TargetCycleTimeSec { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? CurrentCycleTimeSec { get; set; }

    // Nullable Foreign Key (FK) for the tool slot
    public int? CurrentToolId { get; set; }
    public Tool? CurrentTool { get; set; }

    // Related data
    public ICollection<MachineStatusEvent> StatusEvents { get; set; } = [];
    public ICollection<TelemetryRaw> RawTelemetry { get; set; } = [];
    public ICollection<TelemetryHistory5Min> History5Min { get; set; } = [];
    public ICollection<ToolAssignmentHistory> ToolHistory { get; set; } = [];
}