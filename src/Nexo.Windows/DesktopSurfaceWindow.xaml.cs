using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace Nexo.Windows;

public partial class DesktopSurfaceWindow : Window
{
    private readonly DispatcherTimer _clock = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly DispatcherTimer _metrics = new() { Interval = TimeSpan.FromSeconds(2) };
    private readonly SystemPerformanceReader _reader = new();
    public DesktopSurfaceWindow()
    {
        InitializeComponent();
        _clock.Tick += (_, _) => Clock.Text = DateTime.Now.ToString("HH:mm:ss");
        _metrics.Tick += (_, _) => UpdateMetrics();
        Loaded += (_, _) => { AttachToDesktop(); _clock.Start(); _metrics.Start(); UpdateMetrics(); };
        Closed += (_, _) => { _clock.Stop(); _metrics.Stop(); };
    }
    private void UpdateMetrics()
    {
        var s = _reader.Read();
        Cpu.Text = $"CPU  {s.Cpu:0}%"; CpuBar.Value = s.Cpu;
        Ram.Text = $"RAM  {s.Ram:0}%"; RamBar.Value = s.Ram;
    }
    private void AttachToDesktop()
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        var progman = FindWindow("Progman", null);
        if (progman == IntPtr.Zero) return;
        SendMessageTimeout(progman, 0x052C, IntPtr.Zero, IntPtr.Zero, 0, 1000, out _);
        IntPtr worker = IntPtr.Zero;
        EnumWindows((top, _) =>
        {
            var view = FindWindowEx(top, IntPtr.Zero, "SHELLDLL_DefView", null);
            if (view != IntPtr.Zero) worker = FindWindowEx(IntPtr.Zero, top, "WorkerW", null);
            return true;
        }, IntPtr.Zero);
        if (worker == IntPtr.Zero) worker = progman;
        SetParent(hwnd, worker);
        var bounds = SystemParameters.WorkArea;
        SetWindowPos(hwnd, IntPtr.Zero, 0, 0, (int)SystemParameters.PrimaryScreenWidth, (int)SystemParameters.PrimaryScreenHeight, 0x0040);
    }
    private void OpenPerformance(object sender, RoutedEventArgs e) => System.Windows.Application.Current.MainWindow?.Show();
    private void OpenStorage(object sender, RoutedEventArgs e) => Application.Current.MainWindow?.Show();
    private void OpenNetwork(object sender, RoutedEventArgs e) => Application.Current.MainWindow?.Show();

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
    [DllImport("user32.dll", SetLastError=true)] private static extern IntPtr FindWindow(string? cls, string? title);
    [DllImport("user32.dll", SetLastError=true)] private static extern IntPtr FindWindowEx(IntPtr parent, IntPtr childAfter, string? cls, string? title);
    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);
    [DllImport("user32.dll", SetLastError=true)] private static extern IntPtr SetParent(IntPtr child, IntPtr parent);
    [DllImport("user32.dll")] private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam, uint flags, uint timeout, out IntPtr result);
    [DllImport("user32.dll", SetLastError=true)] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
}