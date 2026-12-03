namespace CookieCraft.Shared.Models;

/// <summary>
/// Ingrediente que forma parte de una receta.
/// </summary>
public class Ingrediente
{
    public int Id { get; set; }

    /// <summary>Clave foránea hacia la receta dueña.</summary>
    public int RecetaId { get; set; }

    /// <summary>Nombre del ingrediente (p. ej. "Harina").</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Cantidad con unidad (p. ej. "200 g", "2 unidades").</summary>
    public string Cantidad { get; set; } = string.Empty;
}
