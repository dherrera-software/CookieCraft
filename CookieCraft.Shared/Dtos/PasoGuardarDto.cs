namespace CookieCraft.Shared.Dtos;

/// <summary>
/// DTO para crear/editar un paso dentro de una receta.
/// </summary>
public class PasoGuardarDto
{
    public int? Id { get; set; }
    public int Orden { get; set; }
    public string Texto { get; set; } = string.Empty;
}
