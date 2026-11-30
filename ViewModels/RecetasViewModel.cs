using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookieCraft.Services;
using CookieCraft.Shared.Models;

namespace CookieCraft.ViewModels;

/// <summary>
/// ViewModel de la pantalla que muestra las recetas devueltas por la API.
/// Toda la lógica (carga, errores, reintento) vive aquí, no en el code-behind.
/// </summary>
public partial class RecetasViewModel : ObservableObject
{
    private readonly RecetasService _recetasService;

    /// <summary>Lista observable enlazada al CollectionView.</summary>
    public ObservableCollection<Receta> Recetas { get; } = new();

    /// <summary>Texto de estado: cargando, número de datos o error.</summary>
    [ObservableProperty]
    public partial string Estado { get; set; } = "Cargando recetas desde la API...";

    /// <summary>Controla el ActivityIndicator y deshabilita el botón de reintento.</summary>
    [ObservableProperty]
    public partial bool Ocupado { get; set; } = true;

    public RecetasViewModel(RecetasService recetasService)
    {
        _recetasService = recetasService;

        // En MVVM se lanza la carga desde el constructor. El mismo comando se
        // usa después desde el botón "Reintentar" de la página.
        _ = CargarCommand.ExecuteAsync(null);
    }

    /// <summary>
    /// Comando generado por CommunityToolkit.Mvvm: expone CargarCommand a la vista.
    /// </summary>
    [RelayCommand]
    private async Task CargarAsync(CancellationToken cancellationToken)
    {
        Ocupado = true;
        Estado = "Cargando recetas desde la API...";

        try
        {
            var datos = await _recetasService.GetRecetasAsync(cancellationToken);

            Recetas.Clear();
            foreach (var receta in datos)
            {
                Recetas.Add(receta);
            }

            Estado = datos.Count == 0
                ? "La API devolvió 0 recetas."
                : $"{datos.Count} recetas cargadas desde la API.";
        }
        catch (Exception ex)
        {
            // Si la API no está arrancada o la IP es incorrecta, se ve el motivo.
            Estado = $"Error al cargar: {ex.Message}";
        }
        finally
        {
            Ocupado = false;
        }
    }
}
