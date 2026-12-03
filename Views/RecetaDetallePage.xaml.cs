using CookieCraft.ViewModels;

namespace CookieCraft.Views;

public partial class RecetaDetallePage : ContentPage
{
    public RecetaDetallePage(RecetaDetalleViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
