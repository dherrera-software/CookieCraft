using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookieCraft.Services;
using CookieCraft.Shared.Models;

namespace CookieCraft.ViewModels;

/// <summary>
/// ViewModel del detalle de receta. Recibe el id por query string y carga
/// la receta con ingredientes y pasos desde la API (o mock si falla).
/// </summary>
[QueryProperty(nameof(RecetaId), "id")]
public partial class RecetaDetalleViewModel : ObservableObject
{
    private readonly RecetasService _recetasService;
    private readonly FavoritosService _favoritosService;
    private int _ultimoIdCargado;

    [ObservableProperty]
    public partial int RecetaId { get; set; }

    [ObservableProperty]
    public partial Receta? Receta { get; set; }

    [ObservableProperty]
    public partial bool Ocupado { get; set; } = true;

    [ObservableProperty]
    public partial bool UsandoDatosLocales { get; set; }

    [ObservableProperty]
    public partial string? MensajeError { get; set; }

    [ObservableProperty]
    public partial bool EsFavorito { get; set; }

    public bool NoOcupado => !Ocupado;
    public bool TieneReceta => Receta is not null;
    public string TextoFavorito => EsFavorito ? "Quitar de favoritos" : "Añadir a favoritos";
    public string IconoFavorito => EsFavorito ? "❤️" : "🤍";

    partial void OnEsFavoritoChanged(bool value)
    {
        OnPropertyChanged(nameof(TextoFavorito));
        OnPropertyChanged(nameof(IconoFavorito));
    }

    partial void OnOcupadoChanged(bool value) => OnPropertyChanged(nameof(NoOcupado));
    partial void OnRecetaChanged(Receta? value) => OnPropertyChanged(nameof(TieneReceta));

    public RecetaDetalleViewModel(RecetasService recetasService, FavoritosService favoritosService)
    {
        _recetasService = recetasService;
        _favoritosService = favoritosService;
    }

    // Se dispara cuando Shell asigna el parámetro de ruta ?id=...
    partial void OnRecetaIdChanged(int value)
    {
        if (value <= 0 || value == _ultimoIdCargado) return;
        _ = CargarCommand.ExecuteAsync(null);
    }

    [RelayCommand]
    private async Task CargarAsync(CancellationToken cancellationToken)
    {
        if (RecetaId <= 0) return;

        Ocupado = true;
        MensajeError = null;
        UsandoDatosLocales = false;

        try
        {
            Receta = await _recetasService.GetRecetaByIdAsync(RecetaId, cancellationToken);
            if (Receta is null)
            {
                MensajeError = "No se encontró la receta.";
                return;
            }
            _ultimoIdCargado = RecetaId;
        }
        catch
        {
            // Fallback local: muestra el detalle mock si la API no está disponible.
            Receta = ObtenerMock(RecetaId);
            UsandoDatosLocales = Receta is not null;
            MensajeError = Receta is null ? "No se encontró la receta local." : null;
            if (Receta is not null) _ultimoIdCargado = RecetaId;
        }
        finally
        {
            EsFavorito = Receta is not null && _favoritosService.EsFavorito(Receta.Id);
            Ocupado = false;
        }
    }

    [RelayCommand]
    private void ToggleFavorito()
    {
        if (Receta is null) return;
        _favoritosService.Alternar(Receta.Id);
        EsFavorito = _favoritosService.EsFavorito(Receta.Id);
    }

    [RelayCommand]
    private static async Task VolverAsync() => await Shell.Current.GoToAsync("..");

    /// <summary>Mock local para que el detalle funcione sin API.</summary>
    private static Receta? ObtenerMock(int id)
    {
        var mocks = new List<Receta>
        {
            new()
            {
                Id = 1, Nombre = "Galletas de chocolate", Categoria = "Postres",
                Descripcion = "Galletas crujientes por fuera y suaves por dentro, con trozos de chocolate.",
                TiempoPreparacion = 45, Dificultad = "Fácil", Porciones = 12,
                Ingredientes = [new() { Nombre = "Harina de trigo", Cantidad = "200 g" }, new() { Nombre = "Chispas de chocolate", Cantidad = "150 g" }, new() { Nombre = "Mantequilla", Cantidad = "120 g" }],
                Pasos = [new() { NumeroPaso = 1, Instruccion = "Precalienta el horno a 180 °C y prepara una bandeja con papel para hornear." }, new() { NumeroPaso = 2, Instruccion = "Mezcla la mantequilla con el azúcar, agrega la harina y las chispas de chocolate." }, new() { NumeroPaso = 3, Instruccion = "Forma bolitas, colócalas en la bandeja y hornea 12 minutos hasta dorar." }]
            },
            new()
            {
                Id = 2, Nombre = "Pasta carbonara", Categoria = "Pastas",
                Descripcion = "Clásica pasta italiana cremosa con huevo, queso y panceta crujiente.",
                TiempoPreparacion = 25, Dificultad = "Media", Porciones = 4,
                Ingredientes = [new() { Nombre = "Espagueti", Cantidad = "400 g" }, new() { Nombre = "Huevo", Cantidad = "2 unidades" }, new() { Nombre = "Panceta", Cantidad = "150 g" }],
                Pasos = [new() { NumeroPaso = 1, Instruccion = "Cuece la pasta en agua con sal hasta que quede al dente." }, new() { NumeroPaso = 2, Instruccion = "Dora la panceta en una sartén y mezcla los huevos con el queso rallado." }, new() { NumeroPaso = 3, Instruccion = "Combina la pasta caliente con la panceta y la mezcla de huevo fuera del fuego." }]
            },
            new()
            {
                Id = 3, Nombre = "Pancakes esponjosos", Categoria = "Postres",
                Descripcion = "Pancakes suaves y dorados, ideales para un desayuno especial.",
                TiempoPreparacion = 20, Dificultad = "Fácil", Porciones = 6,
                Ingredientes = [new() { Nombre = "Harina", Cantidad = "180 g" }, new() { Nombre = "Leche", Cantidad = "240 ml" }, new() { Nombre = "Huevo", Cantidad = "1 unidad" }],
                Pasos = [new() { NumeroPaso = 1, Instruccion = "Mezcla harina, leche, huevo y una pizca de sal hasta obtener una masa homogénea." }, new() { NumeroPaso = 2, Instruccion = "Vierte porciones en una sartén caliente ligeramente engrasada." }, new() { NumeroPaso = 3, Instruccion = "Cocina por ambos lados hasta que estén dorados y sirve con tu topping favorito." }]
            },
            new()
            {
                Id = 4, Nombre = "Ensalada fresca", Categoria = "Ensaladas",
                Descripcion = "Ensalada ligera y crujiente con vegetales frescos y aderezo simple.",
                TiempoPreparacion = 15, Dificultad = "Fácil", Porciones = 2,
                Ingredientes = [new() { Nombre = "Lechuga", Cantidad = "1 unidad" }, new() { Nombre = "Tomate", Cantidad = "2 unidades" }, new() { Nombre = "Aceite de oliva", Cantidad = "2 cucharadas" }],
                Pasos = [new() { NumeroPaso = 1, Instruccion = "Lava y corta la lechuga y los tomates en trozos medianos." }, new() { NumeroPaso = 2, Instruccion = "Coloca los vegetales en un bol amplio y agrega sal al gusto." }, new() { NumeroPaso = 3, Instruccion = "Aliña con aceite de oliva, mezcla suavemente y sirve al momento." }]
            }
        };
        return mocks.FirstOrDefault(r => r.Id == id);
    }
}
