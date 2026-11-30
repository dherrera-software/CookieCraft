using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CookieCraft.Models;

namespace CookieCraft.ViewModels;

/// <summary>
/// ViewModel de la pantalla de inicio.
/// Expone la lista de recetas que se pinta en el CollectionView
/// y el texto de búsqueda que filtra esa lista.
/// </summary>
public partial class RecipeListViewModel : ObservableObject
{
    // Lista "maestra" con todas las recetas. La colección observable
    // solo contiene las que cumplen el filtro actual.
    private readonly List<Recipe> _allRecipes;

    /// <summary>
    /// Colección observable enlazada al CollectionView.
    /// Al ser observable, la UI se actualiza sola al agregar o quitar ítems.
    /// </summary>
    public ObservableCollection<Recipe> Recipes { get; } = new();

    /// <summary>
    /// Texto del SearchBar. Al ser una propiedad parcial, CommunityToolkit.Mvvm
    /// genera el campo de respaldo y las notificaciones de cambio (es también
    /// la forma recomendada para WinUI / AOT).
    /// </summary>
    [ObservableProperty]
    public partial string SearchText { get; set; }

    public RecipeListViewModel()
    {
        // ⚠️ ORDEN IMPORTANTE:
        // Primero se cargan los datos y DESPUÉS se asigna SearchText.
        // Asignar SearchText dispara OnSearchTextChanged -> ApplyFilter(),
        // que lee _allRecipes. Si se asigna antes, _allRecipes todavía es null
        // y la app se cierra al arrancar con un NullReferenceException.

        // Datos de prueba: imágenes de Unsplash para ver el diseño funcionando.
        _allRecipes = new List<Recipe>
        {
            new()
            {
                Id = 1,
                Title = "Galletas de chocolate",
                ImageUrl = "https://images.unsplash.com/photo-1499636136210-6f4ee915583e?w=600&q=80",
                PrepTime = 45
            },
            new()
            {
                Id = 2,
                Title = "Pasta carbonara",
                ImageUrl = "https://images.unsplash.com/photo-1621996346565-e3dbc646d9a9?w=600&q=80",
                PrepTime = 25
            },
            new()
            {
                Id = 3,
                Title = "Pancakes esponjosos",
                ImageUrl = "https://images.unsplash.com/photo-1567620905732-2d1ec7ab7445?w=600&q=80",
                PrepTime = 20
            },
            new()
            {
                Id = 4,
                Title = "Ensalada fresca",
                ImageUrl = "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=600&q=80",
                PrepTime = 15
            }
        };

        // Valor inicial del buscador (las propiedades parciales no admiten
        // inicializador). Al asignarlo se ejecuta OnSearchTextChanged -> ApplyFilter(),
        // así que la lista queda cargada sin filtro.
        SearchText = string.Empty;

        // Se vuelve a llamar por seguridad: ApplyFilter es idempotente y así la
        // lista queda poblada aunque el setter no notifique un cambio.
        ApplyFilter();
    }

    /// <summary>
    /// Método que genera el toolkit y se ejecuta automáticamente
    /// cada vez que cambia SearchText (mientras el usuario escribe).
    /// </summary>
    partial void OnSearchTextChanged(string value) => ApplyFilter();

    /// <summary>
    /// Vuelca en <see cref="Recipes"/> las recetas que coinciden con la búsqueda.
    /// Si el texto está vacío, se muestran todas.
    /// </summary>
    private void ApplyFilter()
    {
        // Protección: si la lista maestra aún no se ha inicializado
        // (por ejemplo, si el setter de SearchText se dispara antes de tiempo),
        // no hacemos nada en lugar de lanzar una NullReferenceException.
        if (_allRecipes is null)
        {
            return;
        }

        var query = SearchText?.Trim() ?? string.Empty;

        var filtered = string.IsNullOrEmpty(query)
            ? _allRecipes
            : _allRecipes
                .Where(recipe => recipe.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();

        Recipes.Clear();
        foreach (var recipe in filtered)
        {
            Recipes.Add(recipe);
        }
    }
}
