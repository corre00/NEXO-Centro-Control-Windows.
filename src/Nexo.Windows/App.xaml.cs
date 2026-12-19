namespace Nexo.Windows;

public partial class App : System.Windows.Application
{
    private DesktopSurfaceWindow? _desktopSurface;

    protected override void OnStartup(System.Windows.StartupEventArgs e)
    {
        base.OnStartup(e);

        // La superficie pertenece al proceso residente, no a la ventana de ajustes.
        _desktopSurface = new DesktopSurfaceWindow();
        _desktopSurface.Show();
    }

    protected override void OnExit(System.Windows.ExitEventArgs e)
    {
        // Shutdown cierra todas las ventanas; este cierre explícito también libera
        // los temporizadores y recursos propios de la superficie.
        if (_desktopSurface is { IsVisible: true })
            _desktopSurface.Close();

        _desktopSurface = null;
        base.OnExit(e);
    }
}