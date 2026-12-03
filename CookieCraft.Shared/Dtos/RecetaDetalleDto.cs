namespace CookieCraft.Shared.Dtos;

/// <summary>
/// DTO de detalle de receta, incluye ingredientes y pasos.
/// </summary>
public class RecetaDetalleDto : RecetaDto
{
    public List<IngredienteDto> Ingredientes { get; set; } = [];
    public List<PasoDto> Pasos { get; set; } = [];
}
