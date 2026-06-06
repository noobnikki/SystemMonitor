using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Infrastructure.Providers
{
    // P/Invoke Structures
    [StructLayout(LayoutKind.Sequential)]
    internal struct MEMORYSTATUSEX
    {
        internal uint dwLength;
        internal uint dwMemoryLoad;
        internal ulong ullTotalPhys;
        internal ulong ullAvailPhys;
        internal ulong ullTotalPageFile;
        internal ulong ullAvailPageFile;
        internal ulong ullTotalVirtual;
        internal ulong ullAvailVirtual;
        internal ulong ullAvailExtendedVirtual;
    }

    internal static class NativeMethods
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);
    }

    //To prevent CA1416 and formally marks this class as Windows-only
    [SupportedOSPlatform("windows")]
    public class WindowsMetricsProvider : ISystemMetricsProvider
    {
        private readonly PerformanceCounter _cpuCounter;

        public WindowsMetricsProvider()
        {
            // Initialise the CPU counter. The first call always returns 0.
            _cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            _cpuCounter.NextValue(); 
        }

        public Task<SystemMetrics> GetMetricsAsync(CancellationToken cancellationToken)
        {
            float cpuPercent = 0;
            try
            {
                cpuPercent = _cpuCounter.NextValue();
            }
            catch (UnauthorizedAccessException)
            {
                // Performance counters require specific privileges in Windows
                cpuPercent = -1; 
            }
            
            var memStatus = new MEMORYSTATUSEX();
            memStatus.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            NativeMethods.GlobalMemoryStatusEx(ref memStatus);

            double totalRamMb = memStatus.ullTotalPhys / (1024.0 * 1024.0);
            double availRamMb = memStatus.ullAvailPhys / (1024.0 * 1024.0);
            double usedRamMb = totalRamMb - availRamMb;

            // Disk Calculation (Primary Drive)
            var drive = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory) ?? "C:\\");
            double totalDiskMb = drive.TotalSize / (1024.0 * 1024.0);
            double usedDiskMb = (drive.TotalSize - drive.AvailableFreeSpace) / (1024.0 * 1024.0);

            return Task.FromResult(new SystemMetrics(cpuPercent, usedRamMb, totalRamMb, usedDiskMb, totalDiskMb, DateTimeOffset.UtcNow));
        }
    }
}