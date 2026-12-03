using System.Net.Http.Json;
using CookieCraft.Shared.Models;

namespace CookieCraft.Services;

/// <summary>
/// Servicio que consume la API de recetas del Dashboard Blazor usando el DTO compartido.
/// </summary>
public class RecetasService
{
    // URL base de la API del Dashboard. Cambia SOLO esta constante en tu entorno:
    //   - Windows (mismo PC):        http://localhost:5149
    //   - Emulador Android:          http://10.0.2.2:5149
    //   - Dispositivo físico en LAN: http://192.168.1.12:5149  (IP del PC)
    // El Dashboard debe escuchar en 0.0.0.0 para aceptar conexiones desde fuera.
    public const string ApiBaseUrl = "http://192.168.1.12:5149";

    private readonly HttpClient _httpClient;

    // El HttpClient se configura en MauiProgram.cs con esta BaseAddress.
    public RecetasService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Descarga las recetas de /api/recetas y las deserializa al modelo compartido.
    /// </summary>
    public async Task<List<Receta>> GetRecetasAsync(CancellationToken cancellationToken = default)
    {
        var recetas = await _httpClient.GetFromJsonAsync<List<Receta>>(
            "api/recetas", cancellationToken);

        // GetFromJsonAsync puede devolver null si el cuerpo es "null".
        return recetas ?? new List<Receta>();
    }

    /// <summary>
    /// Obtiene el detalle de una receta (incluye ingredientes y pasos).
    /// </summary>
    public async Task<Receta?> GetRecetaByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<Receta>(
            $"api/recetas/{id}", cancellationToken);
    }

    /// <summary>
    /// Obtiene una receta por Id con manejo de errores controlado.
    /// </summary>
    public async Task<ResultadoApi<Receta>> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var receta = await _httpClient.GetFromJsonAsync<Receta>(
                $"api/recetas/{id}", cancellationToken);

            if (receta is null)
            {
                return ResultadoApi<Receta>.Fallo("No se encontró la receta.");
            }

            return ResultadoApi<Receta>.Ok(receta);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi<Receta>.Fallo("No se pudo conectar con el servidor.");
        }
    }

    /// <summary>
    /// Crea una receta nueva en la API.
    /// </summary>
    public async Task<ResultadoApi<Receta>> CrearAsync(Receta receta, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/recetas", receta, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                var creada = await response.Content.ReadFromJsonAsync<Receta>(cancellationToken: cancellationToken);
                return ResultadoApi<Receta>.Ok(creada);
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return ResultadoApi<Receta>.Fallo("Datos inválidos. Revisa los campos del formulario.");
            }

            return ResultadoApi<Receta>.Fallo("No se pudo crear la receta.");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi<Receta>.Fallo("No se pudo conectar con el servidor.");
        }
    }

    /// <summary>
    /// Actualiza una receta existente en la API.
    /// </summary>
    public async Task<ResultadoApi> ActualizarAsync(int id, Receta receta, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/recetas/{id}", receta, cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return ResultadoApi.Ok();
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return ResultadoApi.Fallo("No se encontró la receta para actualizar.");
            }

            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                return ResultadoApi.Fallo("Datos inválidos. Revisa los campos del formulario.");
            }

            return ResultadoApi.Fallo("No se pudo actualizar la receta.");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi.Fallo("No se pudo conectar con el servidor.");
        }
    }

    /// <summary>
    /// Elimina una receta por Id.
    /// </summary>
    public async Task<ResultadoApi> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/recetas/{id}", cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return ResultadoApi.Ok();
            }

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return ResultadoApi.Fallo("No se encontró la receta para eliminar.");
            }

            return ResultadoApi.Fallo("No se pudo eliminar la receta.");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi.Fallo("No se pudo conectar con el servidor.");
        }
    }
}
