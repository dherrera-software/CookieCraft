using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookieCraft.Services;
using CookieCraft.Shared.Models;

namespace CookieCraft.ViewModels;

/// <summary>
/// ViewModel del formulario para crear o editar una receta.
/// Recibe el id por query string: si es 0 o no viene, crea; si existe, edita.
/// </summary>
[QueryProperty(nameof(RecetaId), "id")]
public partial class RecetaFormViewModel : ObservableObject
{
    private readonly RecetasService _recetasService;
    private int _ultimoIdCargado;

    public List<string> Dificultades { get; } = ["Fácil", "Media", "Difícil"];

    [ObservableProperty]
    public partial int RecetaId { get; set; }

    [ObservableProperty]
    public partial string TituloPagina { get; set; } = "Nueva receta";

    [ObservableProperty]
    public partial string Nombre { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Categoria { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string TiempoPreparacion { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Dificultad { get; set; } = "Fácil";

    [ObservableProperty]
    public partial string Porciones { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool Ocupado { get; set; }

    [ObservableProperty]
    public partial string MensajeError { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ErrorNombre { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ErrorCategoria { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ErrorTiempoPreparacion { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ErrorDificultad { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ErrorPorciones { get; set; } = string.Empty;

    public bool NoOcupado => !Ocupado;
    public bool TieneMensajeError => !string.IsNullOrWhiteSpace(MensajeError);
    public bool TieneErrorNombre => !string.IsNullOrWhiteSpace(ErrorNombre);
    public bool TieneErrorCategoria => !string.IsNullOrWhiteSpace(ErrorCategoria);
    public bool TieneErrorTiempoPreparacion => !string.IsNullOrWhiteSpace(ErrorTiempoPreparacion);
    public bool TieneErrorDificultad => !string.IsNullOrWhiteSpace(ErrorDificultad);
    public bool TieneErrorPorciones => !string.IsNullOrWhiteSpace(ErrorPorciones);

    partial void OnOcupadoChanged(bool value) => OnPropertyChanged(nameof(NoOcupado));
    partial void OnMensajeErrorChanged(string value) => OnPropertyChanged(nameof(TieneMensajeError));
    partial void OnErrorNombreChanged(string value) => OnPropertyChanged(nameof(TieneErrorNombre));
    partial void OnErrorCategoriaChanged(string value) => OnPropertyChanged(nameof(TieneErrorCategoria));
    partial void OnErrorTiempoPreparacionChanged(string value) => OnPropertyChanged(nameof(TieneErrorTiempoPreparacion));
    partial void OnErrorDificultadChanged(string value) => OnPropertyChanged(nameof(TieneErrorDificultad));
    partial void OnErrorPorcionesChanged(string value) => OnPropertyChanged(nameof(TieneErrorPorciones));

    public RecetaFormViewModel(RecetasService recetasService)
    {
        _recetasService = recetasService;
    }

    /// <summary>
    /// Se dispara cuando Shell asigna el parámetro ?id=...
    /// </summary>
    partial void OnRecetaIdChanged(int value)
    {
        if (value <= 0)
        {
            PrepararNuevo();
            return;
        }

        if (value == _ultimoIdCargado) return;
        _ = CargarRecetaCommand.ExecuteAsync(null);
    }

    /// <summary>
    /// Reinicia el formulario para crear una receta nueva.
    /// </summary>
    public void PrepararNuevo()
    {
        _ultimoIdCargado = 0;
        RecetaId = 0;
        TituloPagina = "Nueva receta";
        Nombre = string.Empty;
        Categoria = string.Empty;
        TiempoPreparacion = string.Empty;
        Dificultad = "Fácil";
        Porciones = string.Empty;
        LimpiarErrores();
    }

    [RelayCommand]
    private async Task CargarRecetaAsync(CancellationToken cancellationToken)
    {
        if (RecetaId <= 0) return;

        Ocupado = true;
        LimpiarErrores();

        try
        {
            var resultado = await _recetasService.ObtenerPorIdAsync(RecetaId, cancellationToken);
            if (!resultado.Exito || resultado.Datos is null)
            {
                MensajeError = resultado.Error ?? "No se pudo cargar la receta.";
                return;
            }

            var receta = resultado.Datos;
            Nombre = receta.Nombre;
            Categoria = receta.Categoria;
            TiempoPreparacion = receta.TiempoPreparacion.ToString();
            Dificultad = string.IsNullOrWhiteSpace(receta.Dificultad) ? "Fácil" : receta.Dificultad;
            Porciones = receta.Porciones.ToString();
            TituloPagina = "Editar receta";
            _ultimoIdCargado = RecetaId;
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand]
    private async Task GuardarAsync(CancellationToken cancellationToken)
    {
        if (Ocupado) return;
        if (!ValidarFormulario()) return;

        Ocupado = true;
        MensajeError = string.Empty;

        try
        {
            var receta = ConstruirReceta();

            if (RecetaId <= 0)
            {
                var resultado = await _recetasService.CrearAsync(receta, cancellationToken);
                if (!resultado.Exito)
                {
                    MensajeError = resultado.Error ?? "No se pudo crear la receta.";
                    return;
                }
            }
            else
            {
                var resultado = await _recetasService.ActualizarAsync(RecetaId, receta, cancellationToken);
                if (!resultado.Exito)
                {
                    MensajeError = resultado.Error ?? "No se pudo actualizar la receta.";
                    return;
                }
            }

            await Shell.Current.GoToAsync("..");
        }
        finally
        {
            Ocupado = false;
        }
    }

    [RelayCommand]
    private static async Task CancelarAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    /// <summary>
    /// Valida los campos del formulario y muestra mensajes visibles.
    /// </summary>
    private bool ValidarFormulario()
    {
        LimpiarErrores();
        var valido = true;

        if (string.IsNullOrWhiteSpace(Nombre))
        {
            ErrorNombre = "El nombre es obligatorio.";
            valido = false;
        }
        else if (Nombre.Trim().Length > 100)
        {
            ErrorNombre = "El nombre no puede superar los 100 caracteres.";
            valido = false;
        }

        if (string.IsNullOrWhiteSpace(Categoria))
        {
            ErrorCategoria = "La categoría es obligatoria.";
            valido = false;
        }
        else if (Categoria.Trim().Length > 50)
        {
            ErrorCategoria = "La categoría no puede superar los 50 caracteres.";
            valido = false;
        }

        if (!int.TryParse(TiempoPreparacion, out var tiempo) || tiempo <= 0)
        {
            ErrorTiempoPreparacion = "Ingresa un tiempo mayor a 0.";
            valido = false;
        }

        if (string.IsNullOrWhiteSpace(Dificultad) || !Dificultades.Contains(Dificultad))
        {
            ErrorDificultad = "Selecciona una dificultad válida.";
            valido = false;
        }

        if (!int.TryParse(Porciones, out var porciones) || porciones <= 0)
        {
            ErrorPorciones = "Ingresa una cantidad de porciones mayor a 0.";
            valido = false;
        }

        if (!valido)
        {
            MensajeError = "Revisa los campos marcados antes de guardar.";
        }

        return valido;
    }

    private Receta ConstruirReceta() => new()
    {
        Id = RecetaId,
        Nombre = Nombre.Trim(),
        Categoria = Categoria.Trim(),
        TiempoPreparacion = int.Parse(TiempoPreparacion),
        Dificultad = Dificultad.Trim(),
        Porciones = int.Parse(Porciones),
        // Se conserva vacío; ingredientes/pasos se gestionarán en una tarea posterior.
        Descripcion = string.Empty
    };

    private void LimpiarErrores()
    {
        MensajeError = string.Empty;
        ErrorNombre = string.Empty;
        ErrorCategoria = string.Empty;
        ErrorTiempoPreparacion = string.Empty;
        ErrorDificultad = string.Empty;
        ErrorPorciones = string.Empty;
    }
}
