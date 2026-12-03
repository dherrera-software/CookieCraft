using CookieCraft.BlazorDashboard.Data;
using CookieCraft.Shared.Dtos;
using CookieCraft.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CookieCraft.BlazorDashboard.Endpoints;

/// <summary>
/// Endpoints CRUD para recetas con ingredientes y pasos.
/// </summary>
public static class RecetasEndpoints
{
    private static readonly string[] DificultadesValidas = ["Fácil", "Media", "Difícil"];
    private const int MaxIngredientes = 50;
    private const int MaxPasos = 50;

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

    private static async Task<IResult> ObtenerTodasAsync(
        CookieCraftDbContext db, CancellationToken cancellationToken)
    {
        var recetas = await db.Recetas
            .AsNoTracking()
            .Select(r => new RecetaDto
            {
                Id = r.Id,
                Nombre = r.Nombre,
                Descripcion = r.Descripcion,
                Categoria = r.Categoria,
                TiempoPreparacion = r.TiempoPreparacion,
                Dificultad = r.Dificultad,
                Porciones = r.Porciones
            })
            .ToListAsync(cancellationToken);

        return Results.Ok(recetas);
    }

    private static async Task<IResult> ObtenerPorIdAsync(
        int id, CookieCraftDbContext db, CancellationToken cancellationToken)
    {
        var receta = await db.Recetas
            .AsNoTracking()
            .Include(r => r.Ingredientes)
            .Include(r => r.Pasos)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        return receta is null ? Results.NotFound() : Results.Ok(MapearDetalle(receta));
    }

    private static async Task<IResult> CrearAsync(
        RecetaGuardarDto dto, CookieCraftDbContext db, CancellationToken cancellationToken)
    {
        var errores = ValidarReceta(dto);
        if (errores.Count > 0) return Results.ValidationProblem(errores);

        var receta = new Receta
        {
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion?.Trim() ?? string.Empty,
            Categoria = dto.Categoria.Trim(),
            TiempoPreparacion = dto.TiempoPreparacion,
            Dificultad = dto.Dificultad.Trim(),
            Porciones = dto.Porciones,
            Ingredientes = MapearIngredientes(dto.Ingredientes),
            Pasos = MapearPasos(dto.Pasos)
        };

        db.Recetas.Add(receta);
        await db.SaveChangesAsync(cancellationToken);

        return Results.Created($"/api/recetas/{receta.Id}", MapearDetalle(receta));
    }

    private static async Task<IResult> ActualizarAsync(
        int id, RecetaGuardarDto dto, CookieCraftDbContext db, CancellationToken cancellationToken)
    {
        var existente = await db.Recetas
            .Include(r => r.Ingredientes)
            .Include(r => r.Pasos)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (existente is null) return Results.NotFound();

        var errores = ValidarReceta(dto);
        if (errores.Count > 0) return Results.ValidationProblem(errores);

        existente.Nombre = dto.Nombre.Trim();
        existente.Descripcion = dto.Descripcion?.Trim() ?? string.Empty;
        existente.Categoria = dto.Categoria.Trim();
        existente.TiempoPreparacion = dto.TiempoPreparacion;
        existente.Dificultad = dto.Dificultad.Trim();
        existente.Porciones = dto.Porciones;

        // Sincroniza reemplazando colecciones. Se guarda en dos pasos para evitar
        // conflictos con el índice único (RecetaId, Orden) al reordenar pasos.
        db.Ingredientes.RemoveRange(existente.Ingredientes);
        db.Pasos.RemoveRange(existente.Pasos);
        await db.SaveChangesAsync(cancellationToken);

        existente.Ingredientes = MapearIngredientes(dto.Ingredientes);
        existente.Pasos = MapearPasos(dto.Pasos);
        await db.SaveChangesAsync(cancellationToken);

        return Results.NoContent();
    }

    private static async Task<IResult> EliminarAsync(
        int id, CookieCraftDbContext db, CancellationToken cancellationToken)
    {
        var receta = await db.Recetas.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
        if (receta is null) return Results.NotFound();

        db.Recetas.Remove(receta);
        await db.SaveChangesAsync(cancellationToken);
        return Results.NoContent();
    }

    private static RecetaDetalleDto MapearDetalle(Receta receta) => new()
    {
        Id = receta.Id,
        Nombre = receta.Nombre,
        Descripcion = receta.Descripcion,
        Categoria = receta.Categoria,
        TiempoPreparacion = receta.TiempoPreparacion,
        Dificultad = receta.Dificultad,
        Porciones = receta.Porciones,
        Ingredientes = receta.Ingredientes
            .Select(i => new IngredienteDto
            {
                Id = i.Id, RecetaId = i.RecetaId, Nombre = i.Nombre,
                Cantidad = i.Cantidad, Unidad = i.Unidad
            }).ToList(),
        Pasos = receta.Pasos
            .OrderBy(p => p.Orden)
            .Select(p => new PasoDto
            {
                Id = p.Id, RecetaId = p.RecetaId, Orden = p.Orden, Texto = p.Texto
            }).ToList()
    };

    private static List<Ingrediente> MapearIngredientes(List<IngredienteGuardarDto> dtos) =>
        dtos.Select(i => new Ingrediente
        {
            Nombre = i.Nombre.Trim(),
            Cantidad = i.Cantidad,
            Unidad = i.Unidad.Trim()
        }).ToList();

    // El servidor renumera los pasos en el orden recibido (1..N) para garantizar
    // consecutividad sin huecos ni repetidos.
    private static List<PasoReceta> MapearPasos(List<PasoGuardarDto> dtos) =>
        dtos.Select((p, index) => new PasoReceta
        {
            Orden = index + 1,
            Texto = p.Texto.Trim()
        }).ToList();

    private static Dictionary<string, string[]> ValidarReceta(RecetaGuardarDto dto)
    {
        var errores = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(dto.Nombre))
            errores["nombre"] = ["El nombre es obligatorio."];
        else if (dto.Nombre.Trim().Length > 100)
            errores["nombre"] = ["El nombre no puede superar los 100 caracteres."];

        if (string.IsNullOrWhiteSpace(dto.Categoria))
            errores["categoria"] = ["La categoría es obligatoria."];
        else if (dto.Categoria.Trim().Length > 50)
            errores["categoria"] = ["La categoría no puede superar los 50 caracteres."];

        if (dto.TiempoPreparacion <= 0)
            errores["tiempoPreparacion"] = ["El tiempo de preparación debe ser mayor a 0."];

        if (dto.Porciones <= 0)
            errores["porciones"] = ["Las porciones deben ser mayores a 0."];

        var dificultad = dto.Dificultad?.Trim() ?? string.Empty;
        if (!DificultadesValidas.Contains(dificultad, StringComparer.Ordinal))
            errores["dificultad"] = ["La dificultad debe ser 'Fácil', 'Media' o 'Difícil'."];

        ValidarIngredientes(dto.Ingredientes, errores);
        ValidarPasos(dto.Pasos, errores);

        return errores;
    }

    private static void ValidarIngredientes(List<IngredienteGuardarDto>? ingredientes, Dictionary<string, string[]> errores)
    {
        var lista = ingredientes ?? [];
        if (lista.Count > MaxIngredientes)
        {
            errores["ingredientes"] = [$"No se permiten más de {MaxIngredientes} ingredientes."];
            return;
        }

        for (var i = 0; i < lista.Count; i++)
        {
            var ing = lista[i];
            if (string.IsNullOrWhiteSpace(ing.Nombre))
                errores[$"ingredientes[{i}].nombre"] = ["El nombre del ingrediente es obligatorio."];
            else if (ing.Nombre.Trim().Length > 100)
                errores[$"ingredientes[{i}].nombre"] = ["El nombre del ingrediente no puede superar los 100 caracteres."];

            if (ing.Cantidad <= 0)
                errores[$"ingredientes[{i}].cantidad"] = ["La cantidad debe ser mayor a 0."];

            if (string.IsNullOrWhiteSpace(ing.Unidad))
                errores[$"ingredientes[{i}].unidad"] = ["La unidad es obligatoria."];
            else if (ing.Unidad.Trim().Length > 20)
                errores[$"ingredientes[{i}].unidad"] = ["La unidad no puede superar los 20 caracteres."];
        }
    }

    private static void ValidarPasos(List<PasoGuardarDto>? pasos, Dictionary<string, string[]> errores)
    {
        var lista = pasos ?? [];
        if (lista.Count > MaxPasos)
        {
            errores["pasos"] = [$"No se permiten más de {MaxPasos} pasos."];
            return;
        }

        for (var i = 0; i < lista.Count; i++)
        {
            var paso = lista[i];
            if (string.IsNullOrWhiteSpace(paso.Texto))
                errores[$"pasos[{i}].texto"] = ["El texto del paso es obligatorio."];
            else if (paso.Texto.Trim().Length > 500)
                errores[$"pasos[{i}].texto"] = ["El texto del paso no puede superar los 500 caracteres."];
        }
    }
}
