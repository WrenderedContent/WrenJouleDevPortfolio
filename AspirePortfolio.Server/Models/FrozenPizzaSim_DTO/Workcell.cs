using AspirePortfolio.Server.Models.FrozenPizzaSim_EF;
using Mapster;

namespace AspirePortfolio.Server.Models.FrozenPizzaSim_DTO;

public class Workcell
{
    public string Name { get; set; } = string.Empty;
    public List<Machine_Ordered> Machines { get; set; } = [];
}

public static class WorkcellHelpers
{
    static WorkcellHelpers()
    {
        // Prevent Mapster from infinitely recursing through EF Core back-references
        TypeAdapterConfig<Machine, Machine_Ordered>.NewConfig()
            .MaxDepth(2);
    }

    public static IEnumerable<Workcell> GroupByWorkcell(this IEnumerable<Machine> machines)
    {
        var groupedByTypeCode = machines.GroupBy(m => m.MachineCode.Split('-').First());    // These are all the same workcell
        foreach (var w in groupedByTypeCode)
        {
            var workcellTypeName = w.Key.ToLower().First() switch
            {
                'd' => "Dough",
                'b' => "Box",
                'p' => "Pizza",
                _ => "Line"
            };

            var workcellName = workcellTypeName + " " + string.Join("", w.Key.Skip(1));
            List<Machine_Ordered> orderedMachines = [];

            foreach (var m in w)
            {
                var dto = m.Adapt<Machine_Ordered>();

                var typeCode = m.MachineCode.Contains('-') ? m.MachineCode.Split('-').Last().ToLower() : null;
                if (typeCode is null)
                {
                    dto.WorkcellSequenceIndex = 0;
                }
                else
                {
                    dto.WorkcellSequenceIndex = workcellTypeName switch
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

                orderedMachines.Add(dto);
            }

            yield return new Workcell()
            {
                Name = workcellName,
                Machines = orderedMachines
            };
        }
    }
}
