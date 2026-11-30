namespace CookieCraft;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		// Las rutas de las cuatro pestañas (recetas, home, favorites y myrecipes)
		// se declaran en AppShell.xaml, por lo que ya forman parte del Shell y
		// NO deben registrarse otra vez con Routing.RegisterRoute (daría ambigüedad).
		//
		// Aquí se registran las rutas "sueltas", es decir, páginas a las que se
		// navega con GoToAsync sin ser una pestaña. Ejemplo para el futuro:
		//
		// Routing.RegisterRoute("recipeDetail", typeof(Views.RecipeDetailPage));
	}
}
