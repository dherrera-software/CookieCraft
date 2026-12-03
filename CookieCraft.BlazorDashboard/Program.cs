using CookieCraft.BlazorDashboard.Components;
using CookieCraft.BlazorDashboard.Data;
using CookieCraft.BlazorDashboard.Endpoints;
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
    else
    {
        // Completa recetas existentes que no tengan ingredientes o pasos.
        var semillas = ObtenerRecetasSemilla();
        var existentes = db.Recetas.Include(r => r.Ingredientes).Include(r => r.Pasos).ToList();
        var cambio = false;
        foreach (var receta in existentes)
        {
            var semilla = semillas.FirstOrDefault(s =>
                string.Equals(s.Nombre, receta.Nombre, StringComparison.OrdinalIgnoreCase));
            if (semilla is null) continue;

            if (string.IsNullOrWhiteSpace(receta.Descripcion))
            {
                receta.Descripcion = semilla.Descripcion;
                cambio = true;
            }
            if (receta.Ingredientes.Count == 0)
            {
                receta.Ingredientes.AddRange(semilla.Ingredientes);
                cambio = true;
            }
            if (receta.Pasos.Count == 0)
            {
                receta.Pasos.AddRange(semilla.Pasos);
                cambio = true;
            }
        }
        if (cambio) db.SaveChanges();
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

// API CRUD de recetas (/api/recetas).
app.MapRecetasEndpoints();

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
            new() { Nombre = "Harina de trigo", Cantidad = 200, Unidad = "g" },
            new() { Nombre = "Chispas de chocolate", Cantidad = 150, Unidad = "g" },
            new() { Nombre = "Mantequilla", Cantidad = 120, Unidad = "g" }
        ],
        Pasos =
        [
            new() { Orden = 1, Texto = "Precalienta el horno a 180 °C y prepara una bandeja con papel para hornear." },
            new() { Orden = 2, Texto = "Mezcla la mantequilla con el azúcar, agrega la harina y las chispas de chocolate." },
            new() { Orden = 3, Texto = "Forma bolitas, colócalas en la bandeja y hornea 12 minutos hasta dorar." }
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
            new() { Nombre = "Espagueti", Cantidad = 400, Unidad = "g" },
            new() { Nombre = "Huevo", Cantidad = 2, Unidad = "unidad" },
            new() { Nombre = "Panceta", Cantidad = 150, Unidad = "g" }
        ],
        Pasos =
        [
            new() { Orden = 1, Texto = "Cuece la pasta en agua con sal hasta que quede al dente." },
            new() { Orden = 2, Texto = "Dora la panceta en una sartén y mezcla los huevos con el queso rallado." },
            new() { Orden = 3, Texto = "Combina la pasta caliente con la panceta y la mezcla de huevo fuera del fuego." }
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
            new() { Nombre = "Harina", Cantidad = 180, Unidad = "g" },
            new() { Nombre = "Leche", Cantidad = 240, Unidad = "ml" },
            new() { Nombre = "Huevo", Cantidad = 1, Unidad = "unidad" }
        ],
        Pasos =
        [
            new() { Orden = 1, Texto = "Mezcla harina, leche, huevo y una pizca de sal hasta obtener una masa homogénea." },
            new() { Orden = 2, Texto = "Vierte porciones en una sartén caliente ligeramente engrasada." },
            new() { Orden = 3, Texto = "Cocina por ambos lados hasta que estén dorados y sirve con tu topping favorito." }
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
            new() { Nombre = "Lechuga", Cantidad = 1, Unidad = "unidad" },
            new() { Nombre = "Tomate", Cantidad = 2, Unidad = "unidad" },
            new() { Nombre = "Aceite de oliva", Cantidad = 2, Unidad = "cucharada" }
        ],
        Pasos =
        [
            new() { Orden = 1, Texto = "Lava y corta la lechuga y los tomates en trozos medianos." },
            new() { Orden = 2, Texto = "Coloca los vegetales en un bol amplio y agrega sal al gusto." },
            new() { Orden = 3, Texto = "Aliña con aceite de oliva, mezcla suavemente y sirve al momento." }
        ]
    }
];
