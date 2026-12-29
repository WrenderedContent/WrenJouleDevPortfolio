using AspirePortfolio.Server.Models.FrozenPizzaSim_EF;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspirePortfolio.Server.Models.FrozenPizzaSim_DTO;

public class Machine_Ordered
{
    public int WorkcellSequenceIndex { get; set; } = 0;
    public string MachineCode { get; set; } = string.Empty;
    public string MachineType { get; set; } = string.Empty;

    public decimal TargetCycleTimeSec { get; set; }
    public Tool? CurrentTool { get; set; }
    public IEnumerable<MachineStatusEvent> StatusEvents { get; set; } = [];
    public IEnumerable<TelemetryRaw> RawTelemetry { get; set; } = [];
}
