using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookieCraft.Services;
using CookieCraft.Shared.Dtos;

namespace CookieCraft.ViewModels;

/// <summary>
/// ViewModel de la pestaña Favoritos. Muestra las recetas guardadas localmente.
/// Se actualiza automáticamente cuando FavoritosService cambia.
/// </summary>
public partial class FavoritesViewModel : ObservableObject
{
    private readonly FavoritosService _favoritosService;
    private readonly RecetasService _recetasService;

    public ObservableCollection<RecetaCardItem> Recetas { get; } = new();

    [ObservableProperty]
    public partial bool Ocupado { get; set; }

    [ObservableProperty]
    public partial bool EstaVacio { get; set; } = true;

    [ObservableProperty]
    public partial string Estado { get; set; } = "Todavía no has guardado recetas.";

    public bool NoOcupado => !Ocupado;
    partial void OnOcupadoChanged(bool value) => OnPropertyChanged(nameof(NoOcupado));

    public FavoritesViewModel(FavoritosService favoritosService, RecetasService recetasService)
    {
        _favoritosService = favoritosService;
        _recetasService = recetasService;
        _favoritosService.FavoritosChanged += OnFavoritosChanged;
        _ = CargarCommand.ExecuteAsync(null);
    }

    private void OnFavoritosChanged() => _ = CargarCommand.ExecuteAsync(null);

    [RelayCommand]
    private async Task CargarAsync(CancellationToken cancellationToken)
    {
        Ocupado = true;
        try
        {
            var ids = _favoritosService.ObtenerIds();
            if (ids.Count == 0)
            {
                Recetas.Clear();
                EstaVacio = true;
                Estado = "Todavía no has guardado recetas.";
                return;
            }

            List<RecetaDto> fuente;
            try
            {
                var todas = await _recetasService.GetRecetasAsync(cancellationToken);
                fuente = todas.Count > 0 ? todas : ObtenerMock();
            }
            catch
            {
                fuente = ObtenerMock();
            }

            var favoritas = ids
                .Select(id => fuente.FirstOrDefault(r => r.Id == id))
                .Where(r => r is not null)
                .Select(r => MapearAItem(r!))
                .ToList();

            Recetas.Clear();
            foreach (var item in favoritas) Recetas.Add(item);

            EstaVacio = Recetas.Count == 0;
            Estado = EstaVacio ? "Todavía no has guardado recetas." : $"{Recetas.Count} receta(s) guardada(s).";
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand]
    private static async Task IrADetalleAsync(RecetaCardItem? item)
    {
        if (item is null) return;
        await Shell.Current.GoToAsync($"recetaDetalle?id={item.Id}");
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

    private static string ObtenerIcono(string categoria) => categoria.Trim().ToLowerInvariant() switch
    {
        "postres" => "🍰",
        "pastas" => "🍝",
        "ensaladas" => "🥗",
        _ => "🍽️"
    };

    private static string ObtenerDescripcion(RecetaDto receta) => receta.Categoria.Trim().ToLowerInvariant() switch
    {
        "postres" => $"Un dulce irresistible, perfecto para compartir en {receta.Porciones} porciones.",
        "pastas" => $"Plato reconfortante con sabor casero, listo en {receta.TiempoPreparacion} minutos.",
        "ensaladas" => "Opción fresca y ligera, ideal para una comida rápida y balanceada.",
        _ => $"Receta deliciosa de {receta.Categoria.ToLowerInvariant()}, fácil de preparar en casa."
    };

    private static List<RecetaDto> ObtenerMock() =>
    [
        new() { Id = 1, Nombre = "Galletas de chocolate", Categoria = "Postres", TiempoPreparacion = 45, Dificultad = "Fácil", Porciones = 12, Descripcion = "Galletas crujientes por fuera y suaves por dentro, con trozos de chocolate." },
        new() { Id = 2, Nombre = "Pasta carbonara", Categoria = "Pastas", TiempoPreparacion = 25, Dificultad = "Media", Porciones = 4, Descripcion = "Clásica pasta italiana cremosa con huevo, queso y panceta crujiente." },
        new() { Id = 3, Nombre = "Pancakes esponjosos", Categoria = "Postres", TiempoPreparacion = 20, Dificultad = "Fácil", Porciones = 6, Descripcion = "Pancakes suaves y dorados, ideales para un desayuno especial." },
        new() { Id = 4, Nombre = "Ensalada fresca", Categoria = "Ensaladas", TiempoPreparacion = 15, Dificultad = "Fácil", Porciones = 2, Descripcion = "Ensalada ligera y crujiente con vegetales frescos y aderezo simple." }
    ];
}
