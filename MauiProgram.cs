using CookieCraft.Services;
using CookieCraft.ViewModels;
using CookieCraft.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CookieCraft;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// ---- Inyección de dependencias ----

		// Shell: una única instancia por aplicación, es la raíz de navegación.
		builder.Services.AddSingleton<AppShell>();

		// Servicios: HttpClient tipado apuntando a la API del Dashboard Blazor.
		builder.Services.AddHttpClient<RecetasService>(client =>
			client.BaseAddress = new Uri(RecetasService.ApiBaseUrl));
		builder.Services.AddSingleton<FavoritosService>();

		// ViewModels
		// Singleton: la lista y el texto de búsqueda se conservan al cambiar de pestaña.
		builder.Services.AddSingleton<RecipeListViewModel>();
		builder.Services.AddSingleton<RecetasViewModel>();
		builder.Services.AddSingleton<FavoritesViewModel>();
		// Transient: cada navegación crea un VM limpio con su propio estado.
		builder.Services.AddTransient<RecetaDetalleViewModel>();
		builder.Services.AddTransient<RecetaFormViewModel>();

		// Vistas: Transient porque Shell las resuelve desde el contenedor
		// cada vez que crea el contenido de una pestaña (ContentTemplate).
		// Al ser Transient, cada creación obtiene una página limpia que recibe
		// el ViewModel por constructor.
		builder.Services.AddTransient<RecipeListPage>();
		builder.Services.AddTransient<FavoritesPage>();
		builder.Services.AddTransient<MyRecipesPage>();
		builder.Services.AddTransient<RecetasPage>();
		builder.Services.AddTransient<RecetaDetallePage>();
		builder.Services.AddTransient<RecetaFormPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
