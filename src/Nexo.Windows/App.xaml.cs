namespace Nexo.Windows;
public partial class App : System.Windows.Application
{
    private DesktopSurfaceWindow? _desktopSurface;
    protected override void OnStartup(System.Windows.StartupEventArgs e)
    {
        base.OnStartup(e);
        _desktopSurface = new DesktopSurfaceWindow();
        _desktopSurface.Show();
    }
}