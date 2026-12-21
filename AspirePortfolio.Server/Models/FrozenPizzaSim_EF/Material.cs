using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AspirePortfolio.Server.Models.FrozenPizzaSim_EF;

public class Material
{
    public int MaterialId { get; set; }
    [MaxLength(30)] public string MaterialCode { get; set; } = string.Empty;
    [MaxLength(20)] public string UnitOfMeasure { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal CurrentQuantity { get; set; }

    // Related items
    public ICollection<ColdStorageBatch> ColdStorageBatches { get; set; } = [];
    public ICollection<MaterialTransaction> Transactions { get; set; } = [];
}