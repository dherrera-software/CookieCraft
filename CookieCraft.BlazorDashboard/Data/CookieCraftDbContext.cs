using CookieCraft.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CookieCraft.BlazorDashboard.Data;

/// <summary>
/// Contexto de EF Core para la base de datos SQL Server del Dashboard.
/// Usa los DTOs compartidos como entidades para no duplicar el modelo.
/// </summary>
public class CookieCraftDbContext : DbContext
{
    public CookieCraftDbContext(DbContextOptions<CookieCraftDbContext> options)
        : base(options)
    {
    }

    public DbSet<Receta> Recetas => Set<Receta>();
    public DbSet<Ingrediente> Ingredientes => Set<Ingrediente>();
    public DbSet<Paso> Pasos => Set<Paso>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Receta>(entity =>
        {
            entity.ToTable("Recetas");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(r => r.Descripcion).HasMaxLength(500).IsRequired();
            entity.Property(r => r.Categoria).HasMaxLength(50).IsRequired();
            entity.Property(r => r.Dificultad).HasMaxLength(20).IsRequired();

            entity.HasMany(r => r.Ingredientes)
                .WithOne()
                .HasForeignKey(i => i.RecetaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(r => r.Pasos)
                .WithOne()
                .HasForeignKey(p => p.RecetaId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Ingrediente>(entity =>
        {
            entity.ToTable("Ingredientes");
            entity.HasKey(i => i.Id);
            entity.Property(i => i.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(i => i.Cantidad).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<Paso>(entity =>
        {
            entity.ToTable("Pasos");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Instruccion).HasMaxLength(1000).IsRequired();
        });
    }
}
