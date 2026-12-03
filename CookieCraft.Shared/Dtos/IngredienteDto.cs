namespace CookieCraft.Shared.Dtos;

/// <summary>
/// DTO de ingrediente para lectura.
/// </summary>
public class IngredienteDto
{
    public int Id { get; set; }
    public int RecetaId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public string Unidad { get; set; } = string.Empty;
}
