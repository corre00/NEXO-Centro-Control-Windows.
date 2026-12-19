using System.Diagnostics;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Forms = System.Windows.Forms;

namespace Nexo.Windows;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(2) };
    private readonly Forms.NotifyIcon _tray = new();
    private ulong _lastIdle, _lastKernel, _lastUser;
    private bool _allowExit;

    public MainWindow()
    {
        InitializeComponent();
        MachineText.Text = Environment.MachineName.ToUpperInvariant();
        OsInfo.Text = $"{RuntimeInformation.OSDescription}\nArquitectura: {RuntimeInformation.OSArchitecture}";
        _tray.Icon = System.Drawing.SystemIcons.Application;
        _tray.Text = "NEXO · Centro de Control";
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Mostrar NEXO", null, (_, _) => RestoreFromTray());
        menu.Items.Add("Ocultar NEXO", null, (_, _) => HideToTray());
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add("Salir", null, (_, _) => ExitNexo());
        _tray.ContextMenuStrip = menu;
        _tray.DoubleClick += (_, _) => RestoreFromTray();
        _tray.Visible = true;
        _timer.Tick += (_, _) => RefreshData();
        Loaded += (_, _) => { RefreshData(); _timer.Start(); };
        StateChanged += (_, _) => { if (WindowState == WindowState.Minimized) HideToTray(); };
    }

    private void RefreshData()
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
                    var idleDelta = i - _lastIdle;
                    var percent = total == 0 ? 0 : Math.Clamp(100d * (total - Math.Min(total, idleDelta)) / total, 0, 100);
                    CpuBar.Value = CpuDetailBar.Value = percent;
                    CpuText.Text = CpuDetail.Text = $"{percent:0}%";
                }
                _lastIdle = i; _lastKernel = k; _lastUser = u;
            }
            var mem = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
            if (GlobalMemoryStatusEx(ref mem))
            {
                var used = mem.TotalPhysical == 0 ? 0 : 100d * (mem.TotalPhysical - mem.AvailablePhysical) / mem.TotalPhysical;
                RamBar.Value = RamDetailBar.Value = used;
                RamText.Text = RamDetail.Text = $"{used:0}% · {FormatBytes(mem.TotalPhysical-mem.AvailablePhysical)} / {FormatBytes(mem.TotalPhysical)}";
            }
            var drives = DriveInfo.GetDrives().Where(d => d.IsReady).ToArray();
            var system = drives.FirstOrDefault(d => d.Name.Equals(Path.GetPathRoot(Environment.SystemDirectory), StringComparison.OrdinalIgnoreCase));
            if (system != null && system.TotalSize > 0)
            {
                var used = 100d * (system.TotalSize - system.TotalFreeSpace) / system.TotalSize;
                DiskBar.Value = used; DiskText.Text = $"{used:0}%";
            }
            var uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);
            UptimeInfo.Text = $"Tiempo encendido: {(int)uptime.TotalDays} días · {uptime.Hours:00}:{uptime.Minutes:00} h";
            UpdateInfo.Text = $"Última lectura: {DateTime.Now:HH:mm:ss}";
            StatusText.Text = "Monitorización local activa";
            if (ProcessesPage.Visibility == Visibility.Visible) LoadProcesses();
            if (StoragePage.Visibility == Visibility.Visible) LoadStorage();
            if (NetworkPage.Visibility == Visibility.Visible) LoadNetwork();
        }
        catch (Exception ex) { StatusText.Text = $"Lectura parcial: {ex.Message}"; }
    }

    private void LoadProcesses()
    {
        var rows = new List<ProcessRow>();
        foreach (var p in Process.GetProcesses())
        {
            try { rows.Add(new ProcessRow(p.ProcessName, p.Id, Math.Round(p.WorkingSet64 / 1048576d, 1))); }
            catch { }
            finally { p.Dispose(); }
        }
        ProcessGrid.ItemsSource = rows.OrderByDescending(x => x.MemoryMb).Take(100).ToList();
    }

    private void LoadStorage()
    {
        StorageGrid.ItemsSource = DriveInfo.GetDrives().Where(d => d.IsReady).Select(d => new StorageRow(d.Name, d.VolumeLabel, Math.Round(d.TotalSize/1e9,1), Math.Round(d.TotalFreeSpace/1e9,1), $"{100d*(d.TotalSize-d.TotalFreeSpace)/d.TotalSize:0}%")).ToList();
    }

    private void LoadNetwork()
    {
        NetworkGrid.ItemsSource = NetworkInterface.GetAllNetworkInterfaces().Select(n =>
        {
            var props = n.GetIPProperties();
            var addresses = string.Join(", ", props.UnicastAddresses.Where(a => a.Address.AddressFamily is AddressFamily.InterNetwork or AddressFamily.InterNetworkV6).Select(a => a.Address.ToString()));
            return new NetworkRow(n.Name, n.NetworkInterfaceType.ToString(), n.OperationalStatus.ToString(), n.Speed > 0 ? $"{n.Speed/1_000_000d:0} Mbps" : "—", addresses);
        }).ToList();
    }

    private static string FormatBytes(ulong bytes) => bytes >= 1UL<<30 ? $"{bytes/(double)(1UL<<30):0.0} GB" : $"{bytes/(double)(1UL<<20):0} MB";
    private static ulong ToUInt64(FileTime time) => ((ulong)time.High << 32) | time.Low;

    private void SetPage(Grid page, string title, string subtitle)
    {
        OverviewPage.Visibility = PerformancePage.Visibility = ProcessesPage.Visibility = StoragePage.Visibility = NetworkPage.Visibility = Visibility.Collapsed;
        page.Visibility = Visibility.Visible; PageTitle.Text = title; PageSubtitle.Text = subtitle;
        if (page == ProcessesPage) LoadProcesses();
        if (page == StoragePage) LoadStorage();
        if (page == NetworkPage) LoadNetwork();
    }
    private void ShowOverview(object sender, RoutedEventArgs e) => SetPage(OverviewPage, "CENTRO DE MANDO", "Supervisión local del equipo · Controles propios de NEXO");
    private void ShowPerformance(object sender, RoutedEventArgs e) => SetPage(PerformancePage, "RENDIMIENTO", "Lecturas en tiempo real de CPU y memoria física");
    private void ShowProcesses(object sender, RoutedEventArgs e) => SetPage(ProcessesPage, "PROCESOS", "Procesos visibles para la sesión · consulta de memoria en uso");
    private void ShowStorage(object sender, RoutedEventArgs e) => SetPage(StoragePage, "ALMACENAMIENTO", "Unidades montadas, capacidad y espacio disponible");
    private void ShowNetwork(object sender, RoutedEventArgs e) => SetPage(NetworkPage, "RED Y CONEXIONES", "Interfaces de red, estado y direcciones locales");

    private void HideToTray(object sender, RoutedEventArgs e) => HideToTray();

    private void HideToTray()
    {
        Hide();
        _tray.ShowBalloonTip(1200, "NEXO sigue activo", "Puedes recuperarlo desde el icono del área de notificación.", Forms.ToolTipIcon.Info);
    }
    private void RestoreFromTray()
    {
        Show(); WindowState = WindowState.Normal; Activate();
    }
    private void ExitNexo(object sender, RoutedEventArgs e) => ExitNexo();

    private void ExitNexo()
    {
        if (_allowExit) return;

        _allowExit = true;
        _timer.Stop();
        _tray.Visible = false;
        System.Windows.Application.Current.Shutdown();
    }
    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (!_allowExit) { e.Cancel = true; HideToTray(); }
    }

    protected override void OnClosed(EventArgs e)
    {
        _timer.Stop(); _tray.Visible = false; _tray.Dispose(); base.OnClosed(e);
    }

    [StructLayout(LayoutKind.Sequential)] private struct FileTime { public uint Low; public uint High; }
    [StructLayout(LayoutKind.Sequential)] private struct MemoryStatusEx
    {
        public uint Length, MemoryLoad;
        public ulong TotalPhysical, AvailablePhysical, TotalPageFile, AvailablePageFile, TotalVirtual, AvailableVirtual, AvailableExtendedVirtual;
    }
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool GetSystemTimes(out FileTime idle, out FileTime kernel, out FileTime user);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);

    private sealed record ProcessRow(string Name, int Id, double MemoryMb);
    private sealed record StorageRow(string Name, string Label, double TotalGb, double FreeGb, string Used);
    private sealed record NetworkRow(string Name, string Type, string Status, string Speed, string Addresses);
}