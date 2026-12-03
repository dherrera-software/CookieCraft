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

    /// <summary>Cantidad numérica del ingrediente.</summary>
    public decimal Cantidad { get; set; }

    /// <summary>Unidad de medida (p. ej. "g", "ml", "taza", "unidad").</summary>
    public string Unidad { get; set; } = string.Empty;
}
