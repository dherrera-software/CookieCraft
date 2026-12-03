using System.Net.Http.Json;
using CookieCraft.Shared.Dtos;

namespace CookieCraft.Services;

/// <summary>
/// Servicio que consume la API de recetas del Dashboard Blazor usando DTOs compartidos.
/// </summary>
public class RecetasService
{
    // URL base de la API del Dashboard. Cambia SOLO esta constante en tu entorno.
    public const string ApiBaseUrl = "http://192.168.1.12:5149";

    private readonly HttpClient _httpClient;

    public RecetasService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>Descarga la lista liviana de recetas.</summary>
    public async Task<List<RecetaDto>> GetRecetasAsync(CancellationToken cancellationToken = default)
    {
        var recetas = await _httpClient.GetFromJsonAsync<List<RecetaDto>>("api/recetas", cancellationToken);
        return recetas ?? [];
    }

    /// <summary>Obtiene el detalle de una receta (con ingredientes y pasos).</summary>
    public async Task<RecetaDetalleDto?> GetRecetaByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _httpClient.GetFromJsonAsync<RecetaDetalleDto>($"api/recetas/{id}", cancellationToken);
    }

    /// <summary>Obtiene una receta por Id con manejo de errores controlado.</summary>
    public async Task<ResultadoApi<RecetaDetalleDto>> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var receta = await _httpClient.GetFromJsonAsync<RecetaDetalleDto>($"api/recetas/{id}", cancellationToken);
            return receta is null
                ? ResultadoApi<RecetaDetalleDto>.Fallo("No se encontró la receta.")
                : ResultadoApi<RecetaDetalleDto>.Ok(receta);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi<RecetaDetalleDto>.Fallo("No se pudo conectar con el servidor.");
        }
    }

    /// <summary>Crea una receta nueva en la API.</summary>
    public async Task<ResultadoApi<RecetaDetalleDto>> CrearAsync(RecetaGuardarDto receta, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/recetas", receta, cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var creada = await response.Content.ReadFromJsonAsync<RecetaDetalleDto>(cancellationToken: cancellationToken);
                return ResultadoApi<RecetaDetalleDto>.Ok(creada);
            }
            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                return ResultadoApi<RecetaDetalleDto>.Fallo(await LeerErrorAsync(response, cancellationToken));
            return ResultadoApi<RecetaDetalleDto>.Fallo("No se pudo crear la receta.");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi<RecetaDetalleDto>.Fallo("No se pudo conectar con el servidor.");
        }
    }

    /// <summary>Actualiza una receta existente en la API.</summary>
    public async Task<ResultadoApi> ActualizarAsync(int id, RecetaGuardarDto receta, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/recetas/{id}", receta, cancellationToken);
            if (response.IsSuccessStatusCode) return ResultadoApi.Ok();
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return ResultadoApi.Fallo("No se encontró la receta para actualizar.");
            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                return ResultadoApi.Fallo(await LeerErrorAsync(response, cancellationToken));
            return ResultadoApi.Fallo("No se pudo actualizar la receta.");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi.Fallo("No se pudo conectar con el servidor.");
        }
    }

    /// <summary>Elimina una receta por Id.</summary>
    public async Task<ResultadoApi> EliminarAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/recetas/{id}", cancellationToken);
            if (response.IsSuccessStatusCode) return ResultadoApi.Ok();
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return ResultadoApi.Fallo("No se encontró la receta para eliminar.");
            return ResultadoApi.Fallo("No se pudo eliminar la receta.");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ResultadoApi.Fallo("No se pudo conectar con el servidor.");
        }
    }

    private static async Task<string> LeerErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ValidationProblemResponse>(cancellationToken: cancellationToken);
            var mensaje = problem?.Errors?.SelectMany(e => e.Value).FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(mensaje)) return mensaje;
        }
        catch { /* si no es ValidationProblem, usar mensaje genérico */ }

        return "Datos inválidos. Revisa los campos del formulario.";
    }

    private sealed class ValidationProblemResponse
    {
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
