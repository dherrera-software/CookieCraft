namespace CookieCraft.ViewModels;

/// <summary>
/// Elemento de presentación para la tarjeta de receta en MAUI.
/// Envuelve los datos de la receta con campos visuales (icono y descripción)
/// sin modificar el DTO compartido ni el esquema de base de datos.
/// </summary>
public sealed class RecetaCardItem
{
    public int Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public string Categoria { get; init; } = string.Empty;
    public int TiempoPreparacion { get; init; }
    public string Dificultad { get; init; } = string.Empty;
    public int Porciones { get; init; }
    public string Descripcion { get; init; } = string.Empty;
    public string Icono { get; init; } = "🍽️";
}
