using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CookieCraft.BlazorDashboard.Data;

/// <summary>
/// Factory usada solo por las herramientas de EF Core (dotnet ef).
/// Permite crear migraciones sin ejecutar el arranque completo de la app.
/// </summary>
public class CookieCraftDbContextFactory : IDesignTimeDbContextFactory<CookieCraftDbContext>
{
    public CookieCraftDbContext CreateDbContext(string[] args)
    {
        // dotnet ef puede ejecutarse desde la raíz o desde el proyecto.
        var basePath = Directory.GetCurrentDirectory();
        if (!File.Exists(Path.Combine(basePath, "appsettings.json")))
        {
            basePath = AppContext.BaseDirectory;
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? "Server=localhost\\SQLEXPRESS01;Database=CookieCraftDb;Integrated Security=True;TrustServerCertificate=True;";

        var options = new DbContextOptionsBuilder<CookieCraftDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new CookieCraftDbContext(options);
    }
}
