namespace CookieCraft.Models;

/// <summary>
/// Modelo de datos que representa una receta de cocina.
/// De momento es una clase simple (sin base de datos ni API),
/// suficiente para maquetar la pantalla de inicio.
/// </summary>
public class Recipe
{
    /// <summary>Identificador único de la receta.</summary>
    public int Id { get; init; }

    /// <summary>Nombre de la receta (ej. "Galletas de chocolate").</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>URL de la imagen que se muestra en la tarjeta.</summary>
    public string ImageUrl { get; init; } = string.Empty;

    /// <summary>Tiempo de preparación en minutos.</summary>
    public int PrepTime { get; init; }

    /// <summary>
    /// Texto ya formateado para la interfaz (ej. "25 min").
    /// Se calcula a partir de <see cref="PrepTime"/> para no repetir
    /// la concatenación en el XAML.
    /// </summary>
    public string PrepTimeText => $"{PrepTime} min";
}
