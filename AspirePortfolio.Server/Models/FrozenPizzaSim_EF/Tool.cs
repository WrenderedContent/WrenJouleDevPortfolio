using System.ComponentModel.DataAnnotations;
using System.Reflection.PortableExecutable;

namespace AspirePortfolio.Server.Models.FrozenPizzaSim_EF;

public class Tool
{
    public int ToolId { get; set; }
    [MaxLength(30)] public string ToolCode { get; set; } = string.Empty;
    [MaxLength(255)] public string ToolDescription { get; set;  } = string.Empty;
    [MaxLength(30)] public string MachineType { get; set; } = string.Empty;

    public int PartitioningCount { get; set; }
    public int TargetPiecesPerCycle { get; set; } // Regular int so you can override if a cavity is blocked
    public long TotalCyclesRun { get; set; }
    public long? MaxRatedCycles { get; set; }

    // Navigation: A tool can be installed in at most one machine at a time
    public Machine? AssignedMachine { get; set; }
    public ICollection<ToolAssignmentHistory> AssignmentHistory { get; set; } = [];
}