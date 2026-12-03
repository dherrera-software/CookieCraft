using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CookieCraft.Services;
using CookieCraft.Shared.Dtos;

namespace CookieCraft.ViewModels;

/// <summary>
/// Formulario para crear o editar una receta con ingredientes y pasos.
/// </summary>
[QueryProperty(nameof(RecetaId), "id")]
public partial class RecetaFormViewModel : ObservableObject
{
    private readonly RecetasService _recetasService;
    private int _ultimoIdCargado;

    public List<string> Dificultades { get; } = ["Fácil", "Media", "Difícil"];
    public ObservableCollection<IngredienteFormItem> Ingredientes { get; } = [];
    public ObservableCollection<PasoFormItem> Pasos { get; } = [];

    [ObservableProperty] public partial int RecetaId { get; set; }
    [ObservableProperty] public partial string TituloPagina { get; set; } = "Nueva receta";
    [ObservableProperty] public partial string Nombre { get; set; } = string.Empty;
    [ObservableProperty] public partial string Categoria { get; set; } = string.Empty;
    [ObservableProperty] public partial string TiempoPreparacion { get; set; } = string.Empty;
    [ObservableProperty] public partial string Dificultad { get; set; } = "Fácil";
    [ObservableProperty] public partial string Porciones { get; set; } = string.Empty;
    [ObservableProperty] public partial bool Ocupado { get; set; }
    [ObservableProperty] public partial string MensajeError { get; set; } = string.Empty;
    [ObservableProperty] public partial string ErrorNombre { get; set; } = string.Empty;
    [ObservableProperty] public partial string ErrorCategoria { get; set; } = string.Empty;
    [ObservableProperty] public partial string ErrorTiempoPreparacion { get; set; } = string.Empty;
    [ObservableProperty] public partial string ErrorDificultad { get; set; } = string.Empty;
    [ObservableProperty] public partial string ErrorPorciones { get; set; } = string.Empty;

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

    partial void OnRecetaIdChanged(int value)
    {
        if (value <= 0) { PrepararNuevo(); return; }
        if (value == _ultimoIdCargado) return;
        _ = CargarRecetaCommand.ExecuteAsync(null);
    }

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
        Ingredientes.Clear();
        Pasos.Clear();
        AgregarIngrediente();
        AgregarPaso();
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

            Ingredientes.Clear();
            foreach (var i in receta.Ingredientes)
                Ingredientes.Add(new IngredienteFormItem { Nombre = i.Nombre, Cantidad = i.Cantidad.ToString("0.##"), Unidad = i.Unidad });

            Pasos.Clear();
            foreach (var p in receta.Pasos.OrderBy(x => x.Orden))
                Pasos.Add(new PasoFormItem { Orden = p.Orden, Texto = p.Texto });
            RenumerarPasos();

            _ultimoIdCargado = RecetaId;
        }
        finally { Ocupado = false; }
    }

    [RelayCommand]
    private void AgregarIngrediente() => Ingredientes.Add(new IngredienteFormItem());

    [RelayCommand]
    private void QuitarIngrediente(IngredienteFormItem? item)
    {
        if (item is null) return;
        Ingredientes.Remove(item);
    }

    [RelayCommand]
    private void AgregarPaso()
    {
        Pasos.Add(new PasoFormItem { Orden = Pasos.Count + 1 });
    }

    [RelayCommand]
    private void QuitarPaso(PasoFormItem? item)
    {
        if (item is null) return;
        Pasos.Remove(item);
        RenumerarPasos();
    }

    [RelayCommand]
    private void SubirPaso(PasoFormItem? item)
    {
        if (item is null) return;
        var index = Pasos.IndexOf(item);
        if (index <= 0) return;
        Pasos.Move(index, index - 1);
        RenumerarPasos();
    }

    [RelayCommand]
    private void BajarPaso(PasoFormItem? item)
    {
        if (item is null) return;
        var index = Pasos.IndexOf(item);
        if (index < 0 || index >= Pasos.Count - 1) return;
        Pasos.Move(index, index + 1);
        RenumerarPasos();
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
            var dto = ConstruirDto();
            if (RecetaId <= 0)
            {
                var resultado = await _recetasService.CrearAsync(dto, cancellationToken);
                if (!resultado.Exito) { MensajeError = resultado.Error ?? "No se pudo crear la receta."; return; }
            }
            else
            {
                var resultado = await _recetasService.ActualizarAsync(RecetaId, dto, cancellationToken);
                if (!resultado.Exito) { MensajeError = resultado.Error ?? "No se pudo actualizar la receta."; return; }
            }
            await Shell.Current.GoToAsync("..");
        }
        finally { Ocupado = false; }
    }

    [RelayCommand]
    private static async Task CancelarAsync() => await Shell.Current.GoToAsync("..");

    private bool ValidarFormulario()
    {
        LimpiarErrores();
        var valido = true;

        if (string.IsNullOrWhiteSpace(Nombre)) { ErrorNombre = "El nombre es obligatorio."; valido = false; }
        else if (Nombre.Trim().Length > 100) { ErrorNombre = "El nombre no puede superar los 100 caracteres."; valido = false; }

        if (string.IsNullOrWhiteSpace(Categoria)) { ErrorCategoria = "La categoría es obligatoria."; valido = false; }
        else if (Categoria.Trim().Length > 50) { ErrorCategoria = "La categoría no puede superar los 50 caracteres."; valido = false; }

        if (!int.TryParse(TiempoPreparacion, out var tiempo) || tiempo <= 0)
        { ErrorTiempoPreparacion = "Ingresa un tiempo mayor a 0."; valido = false; }

        if (string.IsNullOrWhiteSpace(Dificultad) || !Dificultades.Contains(Dificultad))
        { ErrorDificultad = "Selecciona una dificultad válida."; valido = false; }

        if (!int.TryParse(Porciones, out var porciones) || porciones <= 0)
        { ErrorPorciones = "Ingresa una cantidad de porciones mayor a 0."; valido = false; }

        if (Ingredientes.Count == 0)
        { MensajeError = "Agrega al menos un ingrediente."; valido = false; }

        foreach (var ing in Ingredientes)
        {
            ing.Error = string.Empty;
            if (string.IsNullOrWhiteSpace(ing.Nombre)) { ing.Error = "Nombre obligatorio."; valido = false; }
            else if (!decimal.TryParse(ing.Cantidad, out var cant) || cant <= 0) { ing.Error = "Cantidad debe ser mayor a 0."; valido = false; }
            else if (string.IsNullOrWhiteSpace(ing.Unidad)) { ing.Error = "Unidad obligatoria."; valido = false; }
        }

        if (Pasos.Count == 0)
        { MensajeError = "Agrega al menos un paso."; valido = false; }

        foreach (var paso in Pasos)
        {
            paso.Error = string.Empty;
            if (string.IsNullOrWhiteSpace(paso.Texto)) { paso.Error = "El texto del paso es obligatorio."; valido = false; }
        }

        if (!valido && string.IsNullOrWhiteSpace(MensajeError))
            MensajeError = "Revisa los campos marcados antes de guardar.";

        return valido;
    }

    private RecetaGuardarDto ConstruirDto() => new()
    {
        Id = RecetaId,
        Nombre = Nombre.Trim(),
        Descripcion = string.Empty,
        Categoria = Categoria.Trim(),
        TiempoPreparacion = int.Parse(TiempoPreparacion),
        Dificultad = Dificultad.Trim(),
        Porciones = int.Parse(Porciones),
        Ingredientes = Ingredientes.Select(i => new IngredienteGuardarDto
        {
            Nombre = i.Nombre.Trim(),
            Cantidad = decimal.Parse(i.Cantidad),
            Unidad = i.Unidad.Trim()
        }).ToList(),
        Pasos = Pasos.Select((p, idx) => new PasoGuardarDto
        {
            Orden = idx + 1,
            Texto = p.Texto.Trim()
        }).ToList()
    };

    private void RenumerarPasos()
    {
        for (var i = 0; i < Pasos.Count; i++) Pasos[i].Orden = i + 1;
    }

    private void LimpiarErrores()
    {
        MensajeError = string.Empty;
        ErrorNombre = string.Empty;
        ErrorCategoria = string.Empty;
        ErrorTiempoPreparacion = string.Empty;
        ErrorDificultad = string.Empty;
        ErrorPorciones = string.Empty;
        foreach (var i in Ingredientes) i.Error = string.Empty;
        foreach (var p in Pasos) p.Error = string.Empty;
    }
}
