using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspirePortfolio.Server.Models.FrozenPizzaSim_EF;

/// <summary>
/// Tracking changing machine status (short term retention)
/// </summary>
public class MachineStatusEvent
{
    public long EventId { get; set; }
    public int MachineId { get; set; }
    public Machine Machine { get; set; } = null!;

    [MaxLength(30)] public string Status { get; set; } = string.Empty;
    public DateTime StartedAtUtc { get; set; }
    public DateTime? EndedAtUtc { get; set; }
}

/// <summary>
/// Tracking tool assignment on machines
/// </summary>
public class ToolAssignmentHistory
{
    public long AssignmentId { get; set; }
    public int MachineId { get; set; }
    public Machine Machine { get; set; } = null!;

    public int? ToolId { get; set; }
    public Tool? Tool { get; set; }

    public DateTime AssignedAtUtc { get; set; }
    public DateTime? RemovedAtUtc { get; set; }
}

/// <summary>
/// Tracking material movements
/// </summary>
public class MaterialTransaction
{
    public long TransactionId { get; set; }
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;

    public int? MachineId { get; set; }
    public Machine? Machine { get; set; }

    public DateTime RecordedAtUtc { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal DeltaQuantity { get; set; }

    [MaxLength(30)] public string Reason { get; set; } = string.Empty;
}