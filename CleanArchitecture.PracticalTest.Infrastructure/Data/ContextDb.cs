using Microsoft.EntityFrameworkCore;
using CleanArchitecture.PracticalTest.Domain.Common;
using CleanArchitecture.PracticalTest.Domain.Entities;

namespace CleanArchitecture.PracticalTest.Infrastructure.Data;

public class ContextDb(DbContextOptions<ContextDb> options) : DbContext(options)
{
    public DbSet<Package> Packages { get; set; }
    public DbSet<Route> Routes { get; set; }
    public DbSet<PackageStatusHistory> PackageStatusHistories { get; set; }

    //public override async Task<int> SaveChangesAsync(
    //   CancellationToken cancellationToken = default)
    //{
    //    foreach (var entry in ChangeTracker.Entries<BaseDomainModel>())
    //    {
    //        if (entry.State == EntityState.Added)
    //        {
    //            entry.Entity.CreatedAt = DateTime.UtcNow;
    //        }

    //        if (entry.State == EntityState.Modified &&
    //            entry.Properties.Any(p => p.IsModified))
    //        {
    //            entry.Entity.UpdatedAt = DateTime.UtcNow;
    //        }
    //    }

    //    return await base.SaveChangesAsync(cancellationToken);
    //}
    public override async Task<int> SaveChangesAsync(
    CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseDomainModel>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
            }

            // 🔹 SOLO actualizar UpdatedAt si NO estamos tocando RowVersion
            if (entry.State == EntityState.Modified &&
                entry.Properties.Any(p => p.IsModified && p.Metadata.Name != nameof(BaseDomainModel.RowVersion)))
            {
                entry.Entity.UpdatedAt = DateTime.UtcNow;
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 🚫 MUY IMPORTANTE: BaseDomainModel NO es tabla
        modelBuilder.Ignore<BaseDomainModel>();

        // ✅ Configuración correcta de RowVersion SOLO en las entidades reales
        modelBuilder.Entity<Package>()
            .Property(p => p.RowVersion)
            .HasColumnType("bytea")
            .IsConcurrencyToken()
            .HasDefaultValueSql("gen_random_bytes(8)")
            .ValueGeneratedOnAddOrUpdate();

        modelBuilder.Entity<PackageStatusHistory>()
            .Property(p => p.RowVersion)
            .HasColumnType("bytea")
            .IsConcurrencyToken()
            .HasDefaultValueSql("gen_random_bytes(8)")
            .ValueGeneratedOnAddOrUpdate();

        // (Route hereda RowVersion; si también lo necesitas explícito, puedes mapearlo igual)
    }
}
