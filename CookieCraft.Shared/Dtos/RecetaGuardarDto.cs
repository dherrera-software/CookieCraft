namespace CookieCraft.Shared.Dtos;

/// <summary>
/// DTO para crear o actualizar una receta con sus ingredientes y pasos.
/// </summary>
public class RecetaGuardarDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public int TiempoPreparacion { get; set; }
    public string Dificultad { get; set; } = string.Empty;
    public int Porciones { get; set; }
    public List<IngredienteGuardarDto> Ingredientes { get; set; } = [];
    public List<PasoGuardarDto> Pasos { get; set; } = [];
}
