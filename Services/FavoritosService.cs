using System.Text.Json;
using Microsoft.Maui.Storage;

namespace CookieCraft.Services;

/// <summary>
/// Persiste los IDs de recetas favoritas en el almacenamiento local del dispositivo.
/// Usa Preferences para que los favoritos sobrevivan al cierre de la app.
/// </summary>
public class FavoritosService
{
    private const string StorageKey = "recetas_favoritas_ids";
    private readonly List<int> _ids;

    /// <summary>Se dispara cuando cambia la lista de favoritos (agregar/quitar).</summary>
    public event Action? FavoritosChanged;

    public FavoritosService()
    {
        _ids = Cargar();
    }

    public IReadOnlyList<int> ObtenerIds() => _ids.ToList();

    public bool EsFavorito(int id) => _ids.Contains(id);

    /// <summary>Agrega o quita un id de favoritos y persiste el cambio.</summary>
    public void Alternar(int id)
    {
        if (_ids.Contains(id))
            _ids.Remove(id);
        else
            _ids.Add(id);

        Guardar();
        FavoritosChanged?.Invoke();
    }

    private static List<int> Cargar()
    {
        var json = Preferences.Get(StorageKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json)) return [];

        try
        {
            return JsonSerializer.Deserialize<List<int>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private void Guardar()
    {
        var json = JsonSerializer.Serialize(_ids);
        Preferences.Set(StorageKey, json);
    }
}
