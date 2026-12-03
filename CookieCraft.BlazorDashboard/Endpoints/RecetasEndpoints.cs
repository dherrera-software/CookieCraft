using CookieCraft.BlazorDashboard.Data;
using CookieCraft.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CookieCraft.BlazorDashboard.Endpoints;

/// <summary>
/// Endpoints CRUD para recetas.
/// Se mantiene separado de Program.cs para que el archivo no crezca demasiado.
/// </summary>
public static class RecetasEndpoints
{
    private static readonly string[] DificultadesValidas = ["Fácil", "Media", "Difícil"];

    /// <summary>
    /// Registra el grupo /api/recetas y todos sus endpoints.
    /// </summary>
    public static IEndpointRouteBuilder MapRecetasEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/recetas");

        group.MapGet("/", ObtenerTodasAsync);
        group.MapGet("/{id:int}", ObtenerPorIdAsync);
        group.MapPost("/", CrearAsync);
        group.MapPut("/{id:int}", ActualizarAsync);
        group.MapDelete("/{id:int}", EliminarAsync);

        return app;
    }

    /// <summary>Devuelve todas las recetas sin detalle pesado.</summary>
    private static async Task<IResult> ObtenerTodasAsync(
        CookieCraftDbContext db,
        CancellationToken cancellationToken)
    {
        var recetas = await db.Recetas
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return Results.Ok(recetas);
    }

    /// <summary>Devuelve una receta por id, incluyendo ingredientes y pasos.</summary>
    private static async Task<IResult> ObtenerPorIdAsync(
        int id,
        CookieCraftDbContext db,
        CancellationToken cancellationToken)
    {
        var receta = await db.Recetas
            .AsNoTracking()
            .Include(r => r.Ingredientes)
            .Include(r => r.Pasos)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        return receta is null ? Results.NotFound() : Results.Ok(receta);
    }

    /// <summary>Crea una receta nueva. Ignora el Id enviado por el cliente.</summary>
    private static async Task<IResult> CrearAsync(
        Receta receta,
        CookieCraftDbContext db,
        CancellationToken cancellationToken)
    {
        var errores = ValidarReceta(receta);
        if (errores.Count > 0)
        {
            return Results.ValidationProblem(errores);
        }

        // El servidor genera el Id; se ignora cualquier valor enviado por el cliente.
        receta.Id = 0;

        // No se crean ingredientes/pasos en este CRUD; se mantienen vacíos.
        receta.Ingredientes = [];
        receta.Pasos = [];

        db.Recetas.Add(receta);
        await db.SaveChangesAsync(cancellationToken);

        return Results.Created($"/api/recetas/{receta.Id}", receta);
    }

    /// <summary>Actualiza una receta existente. El Id de la ruta manda.</summary>
    private static async Task<IResult> ActualizarAsync(
        int id,
        Receta receta,
        CookieCraftDbContext db,
        CancellationToken cancellationToken)
    {
        var existente = await db.Recetas
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (existente is null)
        {
            return Results.NotFound();
        }

        var errores = ValidarReceta(receta);
        if (errores.Count > 0)
        {
            return Results.ValidationProblem(errores);
        }

        // Solo se actualizan los campos del CRUD actual; ingredientes/pasos se conservan.
        existente.Nombre = receta.Nombre.Trim();
        existente.Categoria = receta.Categoria.Trim();
        existente.TiempoPreparacion = receta.TiempoPreparacion;
        existente.Dificultad = receta.Dificultad.Trim();
        existente.Porciones = receta.Porciones;
        existente.Descripcion = receta.Descripcion?.Trim() ?? string.Empty;

        await db.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    /// <summary>Elimina una receta por id.</summary>
    private static async Task<IResult> EliminarAsync(
        int id,
        CookieCraftDbContext db,
        CancellationToken cancellationToken)
    {
        var receta = await db.Recetas
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (receta is null)
        {
            return Results.NotFound();
        }

        db.Recetas.Remove(receta);
        await db.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    /// <summary>
    /// Valida las reglas de negocio del servidor.
    /// Devuelve un diccionario compatible con ValidationProblem.
    /// </summary>
    private static Dictionary<string, string[]> ValidarReceta(Receta receta)
    {
        var errores = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(receta.Nombre))
        {
            errores[nameof(receta.Nombre)] = ["El nombre es obligatorio."];
        }
        else if (receta.Nombre.Trim().Length > 100)
        {
            errores[nameof(receta.Nombre)] = ["El nombre no puede superar los 100 caracteres."];
        }

        if (string.IsNullOrWhiteSpace(receta.Categoria))
        {
            errores[nameof(receta.Categoria)] = ["La categoría es obligatoria."];
        }
        else if (receta.Categoria.Trim().Length > 50)
        {
            errores[nameof(receta.Categoria)] = ["La categoría no puede superar los 50 caracteres."];
        }

        if (receta.TiempoPreparacion <= 0)
        {
            errores[nameof(receta.TiempoPreparacion)] = ["El tiempo de preparación debe ser mayor a 0."];
        }

        if (receta.Porciones <= 0)
        {
            errores[nameof(receta.Porciones)] = ["Las porciones deben ser mayores a 0."];
        }

        var dificultad = receta.Dificultad?.Trim() ?? string.Empty;
        if (!DificultadesValidas.Contains(dificultad, StringComparer.Ordinal))
        {
            errores[nameof(receta.Dificultad)] =
                ["La dificultad debe ser 'Fácil', 'Media' o 'Difícil'."];
        }

        return errores;
    }
}
