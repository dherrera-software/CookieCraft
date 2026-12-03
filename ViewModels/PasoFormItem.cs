using CommunityToolkit.Mvvm.ComponentModel;

namespace CookieCraft.ViewModels;

/// <summary>
/// Item editable de paso en el formulario de receta.
/// </summary>
public partial class PasoFormItem : ObservableObject
{
    [ObservableProperty] public partial int Orden { get; set; }
    [ObservableProperty] public partial string Texto { get; set; } = string.Empty;
    [ObservableProperty] public partial string Error { get; set; } = string.Empty;

    public bool TieneError => !string.IsNullOrWhiteSpace(Error);
    partial void OnErrorChanged(string value) => OnPropertyChanged(nameof(TieneError));
}
