using CookieCraft.ViewModels;

namespace CookieCraft.Views;

public partial class RecetasPage : ContentPage
{
    // El ViewModel llega por inyección de dependencias (ver MauiProgram.cs).
    public RecetasPage(RecetasViewModel viewModel)
    {
        InitializeComponent();

        // Se asigna aquí porque la página se construye con DI, no con XAML.
        BindingContext = viewModel;
    }
}
