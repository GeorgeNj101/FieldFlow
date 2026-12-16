using Microsoft.EntityFrameworkCore;
using FieldFlow.Api.Models;
namespace FieldFlow.Api.Data;

public class FieldFlowDbContext : DbContext
{
    public FieldFlowDbContext(DbContextOptions<FieldFlowDbContext> options) : base(options)
    {
        
    }

    public DbSet<WorkOrder> WorkOrders => Set<WorkOrder>();
    public DbSet<Technician> Technicians => Set<Technician>();
    public DbSet<Equipment> Equipment => Set<Equipment>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<WorkOrderStatus>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<Trade>().HaveConversion<string>().HaveMaxLength(20);
        configurationBuilder.Properties<WorkOrderPriority>().HaveConversion<string>().HaveMaxLength(20);

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WorkOrder>()
            .HasOne(w => w.AssignedTechnician)
            .WithMany()
            .HasForeignKey(w => w.AssignedTechnicianId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<WorkOrder>()
            .HasOne(w => w.Equipment)
            .WithMany()
            .HasForeignKey(w => w.EquipmentId)
            .OnDelete(DeleteBehavior.Restrict);

        SampleData.Seed(modelBuilder);
    }
}