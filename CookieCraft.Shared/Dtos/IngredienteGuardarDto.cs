namespace CookieCraft.Shared.Dtos;

/// <summary>
/// DTO para crear/editar un ingrediente dentro de una receta.
/// </summary>
public class IngredienteGuardarDto
{
    public int? Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public string Unidad { get; set; } = string.Empty;
}
