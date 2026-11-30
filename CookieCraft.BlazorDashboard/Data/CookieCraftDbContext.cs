using CookieCraft.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CookieCraft.BlazorDashboard.Data;

/// <summary>
/// Contexto de EF Core para la base de datos SQL Server del Dashboard.
/// Usa el DTO compartido Receta como entidad para no duplicar el modelo.
/// </summary>
public class CookieCraftDbContext : DbContext
{
    public CookieCraftDbContext(DbContextOptions<CookieCraftDbContext> options)
        : base(options)
    {
    }

    public DbSet<Receta> Recetas => Set<Receta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Receta>(entity =>
        {
            entity.ToTable("Recetas");
            entity.HasKey(receta => receta.Id);
            entity.Property(receta => receta.Nombre)
                .HasMaxLength(100)
                .IsRequired();
            entity.Property(receta => receta.Categoria)
                .HasMaxLength(50)
                .IsRequired();
            entity.Property(receta => receta.Dificultad)
                .HasMaxLength(20)
                .IsRequired();
        });
    }
}
