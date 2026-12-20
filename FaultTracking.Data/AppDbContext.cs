using System.Text.RegularExpressions;
using FaultTracking.Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace FaultTracking.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Equipment> Equipment { get; set; } = null!;
    public DbSet<Team> Teams { get; set; } = null!;
    public DbSet<Fault> Faults { get; set; } = null!;
    public DbSet<Intervention> Interventions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Adlari EF'in kendi bulamayacagi iki iliskiyi elle tanitiyoruz
        modelBuilder.Entity<Fault>()
            .HasOne(f => f.ReportedBy)
            .WithMany(u => u.ReportedFaults)
            .HasForeignKey(f => f.ReportedByUserId);

        modelBuilder.Entity<Team>()
            .HasOne(t => t.Leader)
            .WithMany()
            .HasForeignKey(t => t.LeaderUserId);

        // C# adlari (FullName) -> veritabani adlari (full_name)
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            entity.SetTableName(ToSnakeCase(entity.GetTableName()!));

            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(ToSnakeCase(property.Name));
            }
        }

        // Tek istisna: kolonun adi "type" degil "equipment_type"
        modelBuilder.Entity<Equipment>()
            .Property(e => e.Type)
            .HasColumnName("equipment_type");
    }

    private static string ToSnakeCase(string name) =>
        Regex.Replace(name, "(?<!^)([A-Z])", "_$1").ToLowerInvariant();
}
