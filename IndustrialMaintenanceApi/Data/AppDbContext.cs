using IndustrialMaintenanceApi.Models;
using Microsoft.EntityFrameworkCore;

namespace IndustrialMaintenanceApi.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<Technician> Technicians => Set<Technician>();
    public DbSet<MaintenanceTask> MaintenanceTasks => Set<MaintenanceTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => item.InventoryNumber).IsUnique();
            entity.Property(item => item.InventoryNumber).HasMaxLength(40).IsRequired();
            entity.Property(item => item.Name).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Location).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Status).HasConversion<string>();
        });

        modelBuilder.Entity<Technician>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.FullName).HasMaxLength(120).IsRequired();
            entity.Property(item => item.Specialization).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<MaintenanceTask>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Description).HasMaxLength(500).IsRequired();
            entity.Property(item => item.Status).HasConversion<string>();

            entity.HasOne<Equipment>()
                .WithMany()
                .HasForeignKey(item => item.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Technician>()
                .WithMany()
                .HasForeignKey(item => item.TechnicianId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
