using AspirePortfolio.Server.Models.FrozenPizzaSim_EF;
using Mapster;

namespace AspirePortfolio.Server.Models.FrozenPizzaSim_DTO;

public class Workcell
{
    // Constants that are helpful
    public static string RunningStatusName { get; } = "Running";
    public static string IdleStatusName { get; } = "Idle";
    public static string FaultStatusName { get; } = "Fault";

    // Details
    public string Name { get; set; } = string.Empty;
    public List<Machine_Ordered> Machines { get; set; } = [];
    public string CurrentOverallStatus { get; set; } = string.Empty;
}

public static class WorkcellHelpers
{
    /// <summary>
    /// Required: Load in most recent status event, most recent raw telemetry event, and the current "to date" history.<br/>
    /// Does NOT order the machines, though. Just converts to the DTO
    /// </summary>
    /// <param name="machine"></param>
    /// <returns></returns>
    public static Machine_Ordered ConvertToMachine(this Machine machine)
    {
        var lastTelemetry = machine.RawTelemetry.OrderBy(t => t.RecordedAtUtc).LastOrDefault();
        MachineStatusEvent? lastStatus = machine.StatusEvents.Where(t => t.EndedAtUtc is null).OrderBy(t => t.StartedAtUtc).LastOrDefault()
            ?? machine.StatusEvents.OrderBy(t => t.StartedAtUtc).LastOrDefault();

        if (lastStatus is null && lastTelemetry?.Status is string strLastStatus && !string.IsNullOrEmpty(strLastStatus))
        {
            // Fallback to last status event
            lastStatus = new()
            {
                StartedAtUtc = lastTelemetry.RecordedAtUtc,
                Status = lastTelemetry.Status,
                EndedAtUtc = null,
                EventId = -1,
                Machine = machine,
                MachineId = machine.MachineId
            };
        }

        // Convert to Data Transfer Object
        return new Machine_Ordered()
        {
            CurrentTool = machine.CurrentTool,
            MachineCode = machine.MachineCode,
            MachineType = machine.MachineType,
            TargetCycleTimeSec = machine.TargetCycleTimeSec,
            CurrentCycleTime = machine.CurrentCycleTimeSec ?? lastTelemetry?.CycleTimeSec,
            CurrentStatus = lastStatus?.Status ?? "Unknown",
            CurrentStatusSince = lastStatus?.StartedAtUtc ?? lastTelemetry?.RecordedAtUtc ?? DateTime.UtcNow,
            GoodPiecesToday = machine.History5Min.Sum(h => h.TotalGoodPieces) + machine.RawTelemetry.Sum(r => r.GoodPieces),
            ScrapPiecesToday = machine.History5Min.Sum(h => h.TotalScrapPieces) + machine.RawTelemetry.Sum(r => r.ScrapPieces),
            // Do this later
            WorkcellSequenceIndex = 0
        };
    }

    /// <summary>
    /// Groups the machines into workcells and orders them in sequence.
    /// </summary>
    /// <param name="machines"></param>
    /// <returns></returns>
    public static IEnumerable<Workcell> GroupByWorkcell(this IEnumerable<Machine_Ordered> machines)
    {
        // Find machines in the same workcell
        var groupedByTypeCode = machines.GroupBy(m => m.MachineCode.Split('-').First());
        foreach (var w in groupedByTypeCode)
        {
            // Determine the workcell name
            var workcellTypeName = w.Key.ToLower().First() switch
            {
                'd' => "Dough",
                'b' => "Box",
                'p' => "Pizza",
                _ => "Line"
            };

            var workcellName = workcellTypeName + " " + string.Join("", w.Key.Skip(1));

            // Determine the order for the machines inside (workcell index)
            foreach (var m in w)
            {
                var typeCode = m.MachineCode.Contains('-') ? m.MachineCode.Split('-').Last().ToLower() : null;
                if (typeCode is null)
                {
                    m.WorkcellSequenceIndex = 0;
                }
                else
                {
                    m.WorkcellSequenceIndex = workcellTypeName switch
                    {
                        "Dough" => typeCode switch
                        {
                            "m" => 0,
                            "f" => 1,
                            _ => 2,
                        },
                        "Pizza" => typeCode switch
                        {
                            "t" => 0,   // Topping machine; meat slicer
                            "s" => 1,   // Sauce & cheese machine flattens dough and adds sauce and cheese
                            "a" => 2,   // Assembly adds the toppings and slices the pizza
                            "p" => 3,   // Packing puts it in a box
                            _ => 4
                        },
                        _ => 0
                    };
                }
            }

            // Determine the overall status
            string overallStatus = w.Any(m => m.CurrentStatus == Workcell.FaultStatusName) ? Workcell.FaultStatusName
                : w.Any(m => m.CurrentStatus == Workcell.RunningStatusName) ? Workcell.RunningStatusName
                : w.All(m => m.CurrentStatus == Workcell.IdleStatusName) ? Workcell.IdleStatusName
                : string.Join("/", w.Select(m => m.CurrentStatus).Distinct());  // Handle unexpected cases with a fallback

            yield return new Workcell()
            {
                Name = workcellName,
                Machines = w.ToList(),
                CurrentOverallStatus = overallStatus
            };
        }
    }
}
