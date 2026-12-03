using CookieCraft.ViewModels;

namespace CookieCraft.Views;

public partial class RecetaFormPage : ContentPage
{
    public RecetaFormPage(RecetaFormViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
