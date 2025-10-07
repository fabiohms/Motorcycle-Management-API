using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using MotorcycleManagementApi.Domain.Entities;
using MotorcycleManagementApi.Domain.ValueObjects;
using MotorcycleManagementApi.Infrastructure.Persistence.Entities;

namespace MotorcycleManagementApi.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Motorcycle> Motorcycles => Set<Motorcycle>();
    public DbSet<Courier> Couriers => Set<Courier>();
    public DbSet<Rental> Rentals => Set<Rental>();
    public DbSet<MotorcycleRegisteredNotification> MotorcycleRegisteredNotifications => Set<MotorcycleRegisteredNotification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Motorcycle>(b =>
        {
            b.ToTable("motorcycles");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(50);
            b.Property(x => x.Model).IsRequired();
            b.Property(x => x.Year).IsRequired();
            b.Property(x => x.Plate).IsRequired();
            b.HasIndex(x => x.Plate).IsUnique();
        });

        modelBuilder.Entity<Courier>(b =>
        {
            b.ToTable("couriers");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(50);
            b.Property(x => x.Name).IsRequired();
            b.Property(x => x.BirthDate).IsRequired();
            b.Property(x => x.CnhNumber).IsRequired();
            b.Property(x => x.CnhType).IsRequired();
            b.Property(x => x.CnhImagePath);

            // Map Cnpj value object as string column with proper conversion
            b.Property(x => x.Cnpj)
                .HasConversion(
                    cnpj => cnpj.Value,
                    value => new Cnpj(value),
                    new ValueComparer<Cnpj>(
                        (c1, c2) => c1.Value == c2.Value,
                        c => c.Value.GetHashCode(),
                        c => new Cnpj(c.Value)
                    ))
                .HasColumnName("Cnpj")
                .HasMaxLength(18) // Formatted CNPJ length
                .IsRequired();

            b.HasIndex(x => x.Cnpj).IsUnique();
            b.HasIndex(x => x.CnhNumber).IsUnique();
        });

        modelBuilder.Entity<Rental>(b =>
        {
            b.ToTable("rentals");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(50);
            b.Property(x => x.MotorcycleId).HasMaxLength(50).IsRequired();
            b.Property(x => x.CourierId).HasMaxLength(50).IsRequired();
            b.Property(x => x.Plan).IsRequired();
            b.Property(x => x.CreatedAt).IsRequired();
            b.Property(x => x.StartDate).IsRequired();
            b.Property(x => x.ExpectedEndDate).IsRequired();
            b.Property(x => x.EndDate).IsRequired();
            b.HasIndex(x => new { x.MotorcycleId, x.StartDate, x.ExpectedEndDate });
        });

        modelBuilder.Entity<MotorcycleRegisteredNotification>(b =>
        {
            b.ToTable("motorcycle_notifications");
            b.HasKey(x => x.Id);
            b.Property(x => x.Id).HasMaxLength(50);
            b.Property(x => x.MotorcycleId).HasMaxLength(50).IsRequired();
            b.Property(x => x.Plate).IsRequired();
            b.Property(x => x.Year).IsRequired();
            b.Property(x => x.CreatedAt).IsRequired();
            b.HasIndex(x => x.MotorcycleId);
            b.HasIndex(x => x.Year);
        });
    }
}
