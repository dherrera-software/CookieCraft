namespace CookieCraft.Shared.Models;

/// <summary>
/// Paso de preparación dentro de una receta.
/// </summary>
public class PasoReceta
{
    public int Id { get; set; }

    /// <summary>Clave foránea hacia la receta dueña.</summary>
    public int RecetaId { get; set; }

    /// <summary>Orden del paso en la preparación (1, 2, 3...).</summary>
    public int Orden { get; set; }

    /// <summary>Texto/instrucción del paso.</summary>
    public string Texto { get; set; } = string.Empty;
}
