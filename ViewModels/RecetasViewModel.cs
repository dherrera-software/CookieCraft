using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookieCraft.Services;
using CookieCraft.Shared.Dtos;

namespace CookieCraft.ViewModels;

/// <summary>
/// ViewModel de la pantalla de recetas.
/// Carga desde la API; si falla, muestra datos mock locales para que la UI
/// siga siendo útil sin depender de la conexión.
/// </summary>
public partial class RecetasViewModel : ObservableObject
{
    private readonly RecetasService _recetasService;

    /// <summary>Lista observable enlazada al CollectionView.</summary>
    public ObservableCollection<RecetaCardItem> Recetas { get; } = new();

    /// <summary>Texto de estado: cargando, conteo o aviso de datos locales.</summary>
    [ObservableProperty]
    public partial string Estado { get; set; } = "Cargando recetas...";

    /// <summary>Controla el ActivityIndicator y deshabilita el botón de reintento.</summary>
    [ObservableProperty]
    public partial bool Ocupado { get; set; } = true;

    /// <summary>Indica si se están mostrando datos mock por falta de API.</summary>
    [ObservableProperty]
    public partial bool UsandoDatosLocales { get; set; }

    /// <summary>Inverso de Ocupado para ocultar la lista mientras carga.</summary>
    public bool NoOcupado => !Ocupado;

    partial void OnOcupadoChanged(bool value) => OnPropertyChanged(nameof(NoOcupado));

    public RecetasViewModel(RecetasService recetasService)
    {
        _recetasService = recetasService;

        // Se lanza la carga inicial; el mismo comando sirve para "Reintentar".
        _ = CargarCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private async Task CargarAsync(CancellationToken cancellationToken)
    {
        Ocupado = true;
        UsandoDatosLocales = false;
        Estado = "Cargando recetas...";

        try
        {
            var datos = await _recetasService.GetRecetasAsync(cancellationToken);
            CargarLista(datos.Select(MapearAItem));
            Estado = datos.Count == 0
                ? "No hay recetas disponibles."
                : $"{datos.Count} recetas cargadas desde la API.";
        }
        catch
        {
            // Fallback local: la UI se mantiene funcional sin exponer un error técnico.
            CargarLista(ObtenerMock().Select(MapearAItem));
            UsandoDatosLocales = true;
            Estado = "Mostrando datos locales · API desconectada";
        }
        finally
        {
            Ocupado = false;
        }
    }

    /// <summary>Navega al formulario en modo creación.</summary>
    [RelayCommand]
    private static async Task NuevaRecetaAsync()
    {
        await Shell.Current.GoToAsync("recetaForm?id=0");
    }

    /// <summary>Navega al formulario en modo edición.</summary>
    [RelayCommand]
    private static async Task EditarAsync(RecetaCardItem? item)
    {
        if (item is null) return;
        await Shell.Current.GoToAsync($"recetaForm?id={item.Id}");
    }

    /// <summary>Elimina una receta tras confirmar con el usuario.</summary>
    [RelayCommand]
    private async Task EliminarAsync(RecetaCardItem? item)
    {
        if (item is null || Ocupado) return;

        bool confirmar = await Shell.Current.DisplayAlertAsync(
            "Eliminar receta",
            $"¿Seguro que deseas eliminar \"{item.Nombre}\"?",
            "Eliminar",
            "Cancelar");

        if (!confirmar) return;

        Ocupado = true;
        try
        {
            var resultado = await _recetasService.EliminarAsync(item.Id);
            if (!resultado.Exito)
            {
                await Shell.Current.DisplayAlertAsync("Error", resultado.Error ?? "No se pudo eliminar la receta.", "OK");
                return;
            }

            await CargarAsync(CancellationToken.None);
        }
        finally
        {
            Ocupado = false;
        }
    }

    /// <summary>Recarga la lista (usado al volver del formulario).</summary>
    [RelayCommand]
    private async Task RecargarAsync()
    {
        if (Ocupado) return;
        await CargarAsync(CancellationToken.None);
    }

    private void CargarLista(IEnumerable<RecetaCardItem> items)
    {
        Recetas.Clear();
        foreach (var item in items)
        {
            Recetas.Add(item);
        }
    }

    private static RecetaCardItem MapearAItem(RecetaDto receta) => new()
    {
        Id = receta.Id,
        Nombre = receta.Nombre,
        Categoria = receta.Categoria,
        TiempoPreparacion = receta.TiempoPreparacion,
        Dificultad = receta.Dificultad,
        Porciones = receta.Porciones,
        Icono = ObtenerIcono(receta.Categoria),
        Descripcion = ObtenerDescripcion(receta)
    };

    private static string ObtenerIcono(string categoria) =>
        categoria.Trim().ToLowerInvariant() switch
        {
            "postres" => "🍰",
            "pastas" => "🍝",
            "ensaladas" => "🥗",
            "sopas" => "🍲",
            "bebidas" => "🥤",
            "carnes" => "🥩",
            "desayunos" => "🥞",
            _ => "🍽️"
        };

    private static string ObtenerDescripcion(RecetaDto receta) =>
        receta.Categoria.Trim().ToLowerInvariant() switch
        {
            "postres" => $"Un dulce irresistible, perfecto para compartir en {receta.Porciones} porciones.",
            "pastas" => $"Plato reconfortante con sabor casero, listo en {receta.TiempoPreparacion} minutos.",
            "ensaladas" => $"Opción fresca y ligera, ideal para una comida rápida y balanceada.",
            "sopas" => $"Calientita y aromática, perfecta para cualquier momento del día.",
            "bebidas" => $"Refrescante y fácil de preparar para acompañar tus comidas.",
            "carnes" => $"Receta jugosa y llena de sabor para una comida contundente.",
            "desayunos" => $"Empieza el día con energía con esta receta sencilla y deliciosa.",
            _ => $"Receta deliciosa de {receta.Categoria.ToLowerInvariant()}, fácil de preparar en casa."
        };

    /// <summary>Datos locales de respaldo para mostrar la UI sin la API.</summary>
    private static List<RecetaDto> ObtenerMock() =>
    [
        new() { Id = 1, Nombre = "Galletas de chocolate", Categoria = "Postres", TiempoPreparacion = 45, Dificultad = "Fácil", Porciones = 12 },
        new() { Id = 2, Nombre = "Pasta carbonara", Categoria = "Pastas", TiempoPreparacion = 25, Dificultad = "Media", Porciones = 4 },
        new() { Id = 3, Nombre = "Pancakes esponjosos", Categoria = "Postres", TiempoPreparacion = 20, Dificultad = "Fácil", Porciones = 6 },
        new() { Id = 4, Nombre = "Ensalada fresca", Categoria = "Ensaladas", TiempoPreparacion = 15, Dificultad = "Fácil", Porciones = 2 }
    ];
}
