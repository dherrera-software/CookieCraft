namespace CookieCraft;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		// Las rutas de las pestañas (home, recetas, favorites) se declaran en
		// AppShell.xaml, por lo que ya forman parte del Shell y NO deben
		// registrarse otra vez con Routing.RegisterRoute (daría ambigüedad).
		//
		// Rutas "sueltas": páginas a las que se navega con GoToAsync.
		Routing.RegisterRoute("recetaDetalle", typeof(Views.RecetaDetallePage));
		Routing.RegisterRoute("recetaForm", typeof(Views.RecetaFormPage));
	}
}
