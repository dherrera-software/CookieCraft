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
        db.Recetas.AddRange(ObtenerRecetasSemilla());
        db.SaveChanges();
    }
    else if (!db.Ingredientes.Any())
    {
        // La BD ya tenía recetas de la migración anterior: se completan con
        // descripción, ingredientes y pasos sin duplicar registros.
        var semillas = ObtenerRecetasSemilla();
        var existentes = db.Recetas.Include(r => r.Ingredientes).Include(r => r.Pasos).ToList();
        foreach (var receta in existentes)
        {
            var semilla = semillas.FirstOrDefault(s =>
                string.Equals(s.Nombre, receta.Nombre, StringComparison.OrdinalIgnoreCase));
            if (semilla is null) continue;

            receta.Descripcion = semilla.Descripcion;
            if (receta.Ingredientes.Count == 0) receta.Ingredientes.AddRange(semilla.Ingredientes);
            if (receta.Pasos.Count == 0) receta.Pasos.AddRange(semilla.Pasos);
        }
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

// API mínima: lista de recetas (sin detalle pesado).
app.MapGet("/api/recetas", async (CookieCraftDbContext db) =>
    await db.Recetas.AsNoTracking().ToListAsync());

// Detalle de una receta con ingredientes y pasos.
app.MapGet("/api/recetas/{id:int}", async (int id, CookieCraftDbContext db) =>
{
    var receta = await db.Recetas
        .AsNoTracking()
        .Include(r => r.Ingredientes)
        .Include(r => r.Pasos)
        .FirstOrDefaultAsync(r => r.Id == id);

    return receta is null ? Results.NotFound() : Results.Ok(receta);
});

app.Run();

// ---- Datos de semilla (usados en arranque y en upgrade de BD existente) ----
static List<Receta> ObtenerRecetasSemilla() =>
[
    new Receta
    {
        Nombre = "Galletas de chocolate",
        Descripcion = "Galletas crujientes por fuera y suaves por dentro, con trozos de chocolate.",
        Categoria = "Postres",
        TiempoPreparacion = 45,
        Dificultad = "Fácil",
        Porciones = 12,
        Ingredientes =
        [
            new() { Nombre = "Harina de trigo", Cantidad = "200 g" },
            new() { Nombre = "Chispas de chocolate", Cantidad = "150 g" },
            new() { Nombre = "Mantequilla", Cantidad = "120 g" }
        ],
        Pasos =
        [
            new() { NumeroPaso = 1, Instruccion = "Precalienta el horno a 180 °C y prepara una bandeja con papel para hornear." },
            new() { NumeroPaso = 2, Instruccion = "Mezcla la mantequilla con el azúcar, agrega la harina y las chispas de chocolate." },
            new() { NumeroPaso = 3, Instruccion = "Forma bolitas, colócalas en la bandeja y hornea 12 minutos hasta dorar." }
        ]
    },
    new Receta
    {
        Nombre = "Pasta carbonara",
        Descripcion = "Clásica pasta italiana cremosa con huevo, queso y panceta crujiente.",
        Categoria = "Pastas",
        TiempoPreparacion = 25,
        Dificultad = "Media",
        Porciones = 4,
        Ingredientes =
        [
            new() { Nombre = "Espagueti", Cantidad = "400 g" },
            new() { Nombre = "Huevo", Cantidad = "2 unidades" },
            new() { Nombre = "Panceta", Cantidad = "150 g" }
        ],
        Pasos =
        [
            new() { NumeroPaso = 1, Instruccion = "Cuece la pasta en agua con sal hasta que quede al dente." },
            new() { NumeroPaso = 2, Instruccion = "Dora la panceta en una sartén y mezcla los huevos con el queso rallado." },
            new() { NumeroPaso = 3, Instruccion = "Combina la pasta caliente con la panceta y la mezcla de huevo fuera del fuego." }
        ]
    },
    new Receta
    {
        Nombre = "Pancakes esponjosos",
        Descripcion = "Pancakes suaves y dorados, ideales para un desayuno especial.",
        Categoria = "Postres",
        TiempoPreparacion = 20,
        Dificultad = "Fácil",
        Porciones = 6,
        Ingredientes =
        [
            new() { Nombre = "Harina", Cantidad = "180 g" },
            new() { Nombre = "Leche", Cantidad = "240 ml" },
            new() { Nombre = "Huevo", Cantidad = "1 unidad" }
        ],
        Pasos =
        [
            new() { NumeroPaso = 1, Instruccion = "Mezcla harina, leche, huevo y una pizca de sal hasta obtener una masa homogénea." },
            new() { NumeroPaso = 2, Instruccion = "Vierte porciones en una sartén caliente ligeramente engrasada." },
            new() { NumeroPaso = 3, Instruccion = "Cocina por ambos lados hasta que estén dorados y sirve con tu topping favorito." }
        ]
    },
    new Receta
    {
        Nombre = "Ensalada fresca",
        Descripcion = "Ensalada ligera y crujiente con vegetales frescos y aderezo simple.",
        Categoria = "Ensaladas",
        TiempoPreparacion = 15,
        Dificultad = "Fácil",
        Porciones = 2,
        Ingredientes =
        [
            new() { Nombre = "Lechuga", Cantidad = "1 unidad" },
            new() { Nombre = "Tomate", Cantidad = "2 unidades" },
            new() { Nombre = "Aceite de oliva", Cantidad = "2 cucharadas" }
        ],
        Pasos =
        [
            new() { NumeroPaso = 1, Instruccion = "Lava y corta la lechuga y los tomates en trozos medianos." },
            new() { NumeroPaso = 2, Instruccion = "Coloca los vegetales en un bol amplio y agrega sal al gusto." },
            new() { NumeroPaso = 3, Instruccion = "Aliña con aceite de oliva, mezcla suavemente y sirve al momento." }
        ]
    }
];
