namespace CookieCraft.Shared.Dtos;

/// <summary>
/// DTO liviano para listado de recetas (sin ingredientes ni pasos).
/// </summary>
public class RecetaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public int TiempoPreparacion { get; set; }
    public string Dificultad { get; set; } = string.Empty;
    public int Porciones { get; set; }
}
