using AspirePortfolio.Server.Models.FrozenPizzaSim_EF;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspirePortfolio.Server.Models.FrozenPizzaSim_DTO;

public class Machine_Ordered
{
    // Details
    public int WorkcellSequenceIndex { get; set; } = 0;
    public string MachineCode { get; set; } = string.Empty;
    public string MachineType { get; set; } = string.Empty;

    public decimal TargetCycleTimeSec { get; set; }
    public Tool? CurrentTool { get; set; }
    public decimal? CurrentCycleTime { get; set; }
    public int GoodPiecesToday { get; set; }
    public int ScrapPiecesToday { get; set; }
    public string CurrentStatus { get; set; } = string.Empty;
    public DateTime CurrentStatusSince { get; set; }
}
