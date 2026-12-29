using Microsoft.EntityFrameworkCore;

namespace AspirePortfolio.Server.Models.FrozenPizzaSim_EF;

public class PizzaSimDbContext(DbContextOptions<PizzaSimDbContext> options) : DbContext(options)
{
    public DbSet<Tool> Tools => Set<Tool>();
    public DbSet<Machine> Machines => Set<Machine>();
    public DbSet<Material> Materials => Set<Material>();
    public DbSet<ColdStorageBatch> ColdStorageBatches => Set<ColdStorageBatch>();
    public DbSet<MachineStatusEvent> MachineStatusEvents => Set<MachineStatusEvent>();
    public DbSet<ToolAssignmentHistory> ToolAssignmentHistory => Set<ToolAssignmentHistory>();
    public DbSet<TelemetryRaw> TelemetryRaw => Set<TelemetryRaw>();
    public DbSet<TelemetryHistory5Min> TelemetryHistory5Min => Set<TelemetryHistory5Min>();
    public DbSet<MaterialTransaction> MaterialTransactions => Set<MaterialTransaction>();
    public DbSet<SimulatorState> SimulatorState => Set<SimulatorState>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. Custom Primary Keys (names don't match <ClassName>Id convention)
        modelBuilder.Entity<ColdStorageBatch>().HasKey(b => b.BatchId);
        modelBuilder.Entity<MachineStatusEvent>().HasKey(e => e.EventId);
        modelBuilder.Entity<ToolAssignmentHistory>().HasKey(h => h.AssignmentId);
        modelBuilder.Entity<MaterialTransaction>().HasKey(t => t.TransactionId);

        // 2. Composite Primary Key
        modelBuilder.Entity<TelemetryHistory5Min>()
            .HasKey(h => new { h.MachineId, h.BucketStartUtc });

        // 3. 1-to-1 Active Tool Slot Relationship
        modelBuilder.Entity<Machine>()
            .HasOne(m => m.CurrentTool)
            .WithOne(t => t.AssignedMachine)
            .HasForeignKey<Machine>(m => m.CurrentToolId)
            .OnDelete(DeleteBehavior.SetNull);

        // 4. Prevent cascade-delete conflicts on historical tool references
        modelBuilder.Entity<TelemetryRaw>()
            .HasOne(r => r.Tool)
            .WithMany()
            .HasForeignKey(r => r.ToolId)
            .OnDelete(DeleteBehavior.NoAction);

        var utcConverter = new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime, DateTime>(
            v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc));

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                {
                    property.SetValueConverter(utcConverter);
                }
            }
        }
    }
}
