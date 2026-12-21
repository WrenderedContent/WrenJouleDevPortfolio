using System.ComponentModel.DataAnnotations;

namespace AspirePortfolio.Server.Models.FrozenPizzaSim_EF;

public class ColdStorageBatch
{
    public long BatchId { get; set; }
    public int MaterialId { get; set; }
    public Material Material { get; set; } = null!;

    public int QuantityPieces { get; set; }
    public int RemainingPieces { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime ReadyAfterUtc { get; set; }
    [MaxLength(20)] public string Status { get; set; } = "Aging"; // Aging, Ready, Consumed, Scrapped
}