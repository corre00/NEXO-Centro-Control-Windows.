using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Threading;

namespace Nexo.Windows;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private readonly Stopwatch _cpuWatch = Stopwatch.StartNew();
    private ulong _lastIdle, _lastKernel, _lastUser;

    public MainWindow()
    {
        InitializeComponent();
        MachineName.Text = Environment.MachineName;
        DeviceName.Text = Environment.MachineName;
        ArchitectureText.Text = Environment.Is64BitOperatingSystem ? "64 bits" : "32 bits";
        OsText.Text = $"{RuntimeInformation.OSDescription} · {RuntimeInformation.OSArchitecture}";
        _timer.Tick += (_, _) => RefreshReadings();
        Loaded += (_, _) => { RefreshReadings(); _timer.Start(); };
        Closed += (_, _) => _timer.Stop();
    }

    private void RefreshReadings()
    {
        ClockText.Text = DateTime.Now.ToString("HH:mm:ss");
        try
        {
            if (GetSystemTimes(out var idle, out var kernel, out var user))
            {
                var i = ToUInt64(idle); var k = ToUInt64(kernel); var u = ToUInt64(user);
                if (_lastKernel != 0)
                {
                    var total = (k - _lastKernel) + (u - _lastUser);
                    var busy = total > (i - _lastIdle) ? total - (i - _lastIdle) : 0;
                    var percent = total == 0 ? 0 : Math.Clamp(100.0 * busy / total, 0, 100);
                    CpuBar.Value = percent; CpuText.Text = $"{percent:0}%";
                }
                _lastIdle = i; _lastKernel = k; _lastUser = u;
            }

            var memory = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
            if (GlobalMemoryStatusEx(ref memory))
            {
                var used = memory.TotalPhysical == 0 ? 0 : 100.0 * (memory.TotalPhysical - memory.AvailablePhysical) / memory.TotalPhysical;
                RamBar.Value = used; RamText.Text = $"{used:0}%";
            }

            var drive = DriveInfo.GetDrives().FirstOrDefault(d => d.IsReady && d.Name.Equals("C:\\", StringComparison.OrdinalIgnoreCase));
            if (drive is not null && drive.TotalSize > 0)
            {
                var used = 100.0 * (drive.TotalSize - drive.TotalFreeSpace) / drive.TotalSize;
                DiskBar.Value = used; DiskText.Text = $"{used:0}%";
            }
            var uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);
            UptimeText.Text = $"{(int)uptime.TotalDays} d · {uptime.Hours:00}:{uptime.Minutes:00} h";
            UpdateText.Text = $"Lectura local actualizada: {DateTime.Now:HH:mm:ss}";
            StatusText.Text = "Monitorización activa. No se realizan cambios en Windows.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Lectura parcial: {ex.Message}";
        }
    }

    private static ulong ToUInt64(FileTime time) => ((ulong)time.High << 32) | time.Low;

    private static void Launch(string target, string? arguments = null)
    {
        try { Process.Start(new ProcessStartInfo(target, arguments ?? "") { UseShellExecute = true }); }
        catch (Exception ex) { MessageBox.Show($"No se pudo abrir la herramienta.\n{ex.Message}", "NEXO Windows", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private void OpenTaskManager(object sender, RoutedEventArgs e) => Launch("taskmgr.exe");
    private void OpenSettings(object sender, RoutedEventArgs e) => Launch("ms-settings:");
    private void OpenDeviceManager(object sender, RoutedEventArgs e) => Launch("devmgmt.msc");
    private void OpenServices(object sender, RoutedEventArgs e) => Launch("services.msc");
    private void OpenNetwork(object sender, RoutedEventArgs e) => Launch("ms-settings:network-status");
    private void OpenStorage(object sender, RoutedEventArgs e) => Launch("ms-settings:storagesense");

    [StructLayout(LayoutKind.Sequential)]
    private struct FileTime { public uint Low; public uint High; }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MemoryStatusEx
    {
        public uint Length, MemoryLoad;
        public ulong TotalPhysical, AvailablePhysical, TotalPageFile, AvailablePageFile, TotalVirtual, AvailableVirtual, AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetSystemTimes(out FileTime idle, out FileTime kernel, out FileTime user);
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);
}
