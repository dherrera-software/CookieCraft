namespace CookieCraft;

public partial class App : Application
{
	// El Shell llega por inyección de dependencias (registrado en MauiProgram.cs),
	// así el contenedor es el único que crea la instancia.
	private readonly AppShell _appShell;

	public App(AppShell appShell)
	{
		InitializeComponent();

		_appShell = appShell;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(_appShell);
	}
}
