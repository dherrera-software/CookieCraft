namespace CookieCraft.Shared.Dtos;

/// <summary>
/// DTO de paso para lectura.
/// </summary>
public class PasoDto
{
    public int Id { get; set; }
    public int RecetaId { get; set; }
    public int Orden { get; set; }
    public string Texto { get; set; } = string.Empty;
}
