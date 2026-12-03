using CommunityToolkit.Mvvm.ComponentModel;

namespace CookieCraft.ViewModels;

/// <summary>
/// Item editable de ingrediente en el formulario de receta.
/// </summary>
public partial class IngredienteFormItem : ObservableObject
{
    [ObservableProperty] public partial string Nombre { get; set; } = string.Empty;
    [ObservableProperty] public partial string Cantidad { get; set; } = string.Empty;
    [ObservableProperty] public partial string Unidad { get; set; } = string.Empty;
    [ObservableProperty] public partial string Error { get; set; } = string.Empty;

    public bool TieneError => !string.IsNullOrWhiteSpace(Error);
    partial void OnErrorChanged(string value) => OnPropertyChanged(nameof(TieneError));
}
