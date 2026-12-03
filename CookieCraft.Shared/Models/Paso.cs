namespace CookieCraft.Shared.Models;

/// <summary>
/// Paso de preparación dentro de una receta.
/// </summary>
public class Paso
{
    public int Id { get; set; }

    /// <summary>Clave foránea hacia la receta dueña.</summary>
    public int RecetaId { get; set; }

    /// <summary>Orden del paso en la preparación (1, 2, 3...).</summary>
    public int NumeroPaso { get; set; }

    /// <summary>Instrucción a realizar en este paso.</summary>
    public string Instruccion { get; set; } = string.Empty;
}
