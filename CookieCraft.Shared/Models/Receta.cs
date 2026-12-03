namespace CookieCraft.Shared.Models;

/// <summary>
/// DTO compartido entre la app MAUI y el Dashboard Blazor.
/// Representa una receta del catálogo culinario.
/// </summary>
public class Receta
{
    /// <summary>Identificador único de la receta.</summary>
    public int Id { get; set; }

    /// <summary>Nombre de la receta (p. ej. "Pasta Carbonara").</summary>
    public string Nombre { get; set; } = string.Empty;

    /// <summary>Descripción corta de la receta.</summary>
    public string Descripcion { get; set; } = string.Empty;

    /// <summary>Familia culinaria (p. ej. "Postres", "Pastas", "Ensaladas").</summary>
    public string Categoria { get; set; } = string.Empty;

    /// <summary>Tiempo total de preparación en minutos.</summary>
    public int TiempoPreparacion { get; set; }

    /// <summary>Nivel de dificultad: "Fácil", "Media" o "Difícil".</summary>
    public string Dificultad { get; set; } = string.Empty;

    /// <summary>Número de porciones que rinde la receta.</summary>
    public int Porciones { get; set; }

    /// <summary>Ingredientes necesarios para preparar la receta.</summary>
    public List<Ingrediente> Ingredientes { get; set; } = new();

    /// <summary>Pasos ordenados de la preparación.</summary>
    public List<PasoReceta> Pasos { get; set; } = new();
}
