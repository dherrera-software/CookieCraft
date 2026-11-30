using CookieCraft.BlazorDashboard.Components;
using CookieCraft.BlazorDashboard.Data;
using CookieCraft.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Syncfusion.Blazor;

var builder = WebApplication.CreateBuilder(args);

// La clave se lee de appsettings.json (sección Syncfusion:LicenseKey).
// Si está vacía o sigue siendo el marcador, se omite el registro para que
// la app arranque igualmente (Syncfusion queda en modo evaluación).
var syncfusionKey = builder.Configuration["Syncfusion:LicenseKey"];
if (!string.IsNullOrWhiteSpace(syncfusionKey) &&
    syncfusionKey != "PEGA_AQUI_TU_CLAVE_LARGUISIMA")
{
    Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(syncfusionKey);
}

// La clave de DevExpress se lee de appsettings.json (DevExpress:LicenseKey).
// En la distribución NuGet de v26.1 no existe LicenseManager.RegisterLicense:
// el mecanismo oficial es la variable de entorno DevExpress_License, que se
// consulta al crear los componentes. Con clave vacía o marcador no se registra
// nada, para que la app siga arrancando en modo evaluación.
var dxKey = builder.Configuration["DevExpress:LicenseKey"];
if (!string.IsNullOrEmpty(dxKey) && dxKey != "PEGA_AQUI_TU_CLAVE_DE_TEXTO")
{
    Environment.SetEnvironmentVariable("DevExpress_License", dxKey.Trim());
}

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Servicios de DevExpress Blazor (DxBarGauge, DxGrid, etc.).
builder.Services.AddDevExpressBlazor();

// Servicios de Syncfusion Blazor (SfHeatMap, etc.).
builder.Services.AddSyncfusionBlazor();

// Factoría de HttpClient para que los componentes interactivos puedan
// llamar a las APIs propias de la aplicación (p. ej. /api/recetas).
builder.Services.AddHttpClient();

// EF Core + SQL Server. La cadena se lee de appsettings.json
// (ConnectionStrings:DefaultConnection).
builder.Services.AddDbContext<CookieCraftDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// En desarrollo, EF Core crea/actualiza la base y siembra las recetas de prueba.
// En producción conviene ejecutar las migraciones como paso controlado del despliegue.
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<CookieCraftDbContext>();
    db.Database.Migrate();

    if (!db.Recetas.Any())
    {
        db.Recetas.AddRange(
            new Receta
            {
                Nombre = "Galletas de chocolate",
                Categoria = "Postres",
                TiempoPreparacion = 45,
                Dificultad = "Fácil",
                Porciones = 12
            },
            new Receta
            {
                Nombre = "Pasta carbonara",
                Categoria = "Pastas",
                TiempoPreparacion = 25,
                Dificultad = "Media",
                Porciones = 4
            },
            new Receta
            {
                Nombre = "Pancakes esponjosos",
                Categoria = "Postres",
                TiempoPreparacion = 20,
                Dificultad = "Fácil",
                Porciones = 6
            },
            new Receta
            {
                Nombre = "Ensalada fresca",
                Categoria = "Ensaladas",
                TiempoPreparacion = 15,
                Dificultad = "Fácil",
                Porciones = 2
            });
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// API mínima: lee las recetas reales desde SQL Server.
app.MapGet("/api/recetas", async (CookieCraftDbContext db) =>
    await db.Recetas.AsNoTracking().ToListAsync());

app.Run();
