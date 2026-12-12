using System.Runtime.InteropServices;
namespace Nexo.Windows;
public sealed class SystemPerformanceReader
{
    private ulong _idle, _kernel, _user;
    public (double Cpu, double Ram) Read()
    {
        double cpu = 0;
        if (GetSystemTimes(out var i, out var k, out var u))
        {
            var ni=ToU(i); var nk=ToU(k); var nu=ToU(u);
            if (_kernel != 0)
            {
                var total=(nk-_kernel)+(nu-_user);
                var idle=ni-_idle;
                cpu=total==0?0:Math.Clamp(100d*(total-Math.Min(total,idle))/total,0,100);
            }
            _idle=ni; _kernel=nk; _user=nu;
        }
        var mem=new MemoryStatusEx { Length=(uint)Marshal.SizeOf<MemoryStatusEx>() };
        var ram=GlobalMemoryStatusEx(ref mem)&&mem.TotalPhysical>0?100d*(mem.TotalPhysical-mem.AvailablePhysical)/mem.TotalPhysical:0;
        return (cpu,ram);
    }
    private static ulong ToU(FileTime t)=>((ulong)t.High<<32)|t.Low;
    [StructLayout(LayoutKind.Sequential)] private struct FileTime { public uint Low,High; }
    [StructLayout(LayoutKind.Sequential)] private struct MemoryStatusEx { public uint Length,MemoryLoad; public ulong TotalPhysical,AvailablePhysical,TotalPageFile,AvailablePageFile,TotalVirtual,AvailableVirtual,AvailableExtendedVirtual; }
    [DllImport("kernel32.dll")] private static extern bool GetSystemTimes(out FileTime idle,out FileTime kernel,out FileTime user);
    [DllImport("kernel32.dll")] private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);
}