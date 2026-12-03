namespace CookieCraft.Services;

/// <summary>
/// Resultado simple para operaciones de API, evitando que excepciones lleguen a la UI.
/// </summary>
public sealed class ResultadoApi<T>
{
    public bool Exito { get; init; }
    public T? Datos { get; init; }
    public string? Error { get; init; }

    public static ResultadoApi<T> Ok(T? datos) => new() { Exito = true, Datos = datos };
    public static ResultadoApi<T> Fallo(string error) => new() { Exito = false, Error = error };
}

/// <summary>
/// Resultado para operaciones que no devuelven datos (actualizar/eliminar).
/// </summary>
public sealed class ResultadoApi
{
    public bool Exito { get; init; }
    public string? Error { get; init; }

    public static ResultadoApi Ok() => new() { Exito = true };
    public static ResultadoApi Fallo(string error) => new() { Exito = false, Error = error };
}
