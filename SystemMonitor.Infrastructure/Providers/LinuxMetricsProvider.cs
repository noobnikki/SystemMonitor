using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;

namespace SystemMonitor.Infrastructure.Providers
{
    public class LinuxMetricsProvider : ISystemMetricsProvider
    {
        private ulong _prevIdleTime = 0;
        private ulong _prevTotalTime = 0;

        public async Task<SystemMetrics> GetMetricsAsync(CancellationToken cancellationToken)
        {
            // CPU Calculation
            string[] statLines = await File.ReadAllLinesAsync("/proc/stat", cancellationToken);
            string cpuLine = statLines.FirstOrDefault(l => l.StartsWith("cpu ")) ?? "";
            
            var cpuSpan = cpuLine.Split(' ', StringSplitOptions.RemoveEmptyEntries).Skip(1).Select(ulong.Parse).ToArray();
            
            ulong idleTime = cpuSpan[3] + cpuSpan[4]; // idle + iowait
            ulong totalTime = cpuSpan.Aggregate((a, b) => a + b);

            ulong idleDiff = idleTime - _prevIdleTime;
            ulong totalDiff = totalTime - _prevTotalTime;

            double cpuPercent = 0;
            if (totalDiff > 0)
            {
                cpuPercent = (1.0 - ((double)idleDiff / totalDiff)) * 100.0;
            }

            _prevIdleTime = idleTime;
            _prevTotalTime = totalTime;

            // RAM Calculation
            var memLines = await File.ReadAllLinesAsync("/proc/meminfo", cancellationToken);
            double totalRamKb = GetMemValue(memLines, "MemTotal:");
            double availableRamKb = GetMemValue(memLines, "MemAvailable:");
            
            double totalRamMb = totalRamKb / 1024.0;
            double usedRamMb = (totalRamKb - availableRamKb) / 1024.0;

            // Disk Calculation (Root File System)
            var drive = new DriveInfo("/");
            double totalDiskMb = drive.TotalSize / (1024.0 * 1024.0);
            double usedDiskMb = (drive.TotalSize - drive.AvailableFreeSpace) / (1024.0 * 1024.0);

            return new SystemMetrics(cpuPercent, usedRamMb, totalRamMb, usedDiskMb, totalDiskMb, DateTimeOffset.UtcNow);
        }

        private double GetMemValue(string[] lines, string key)
        {
            var line = lines.FirstOrDefault(l => l.StartsWith(key));
            if (line != null)
            {
                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && double.TryParse(parts[1], out double val)) return val;
            }
            return 0;
        }
    }
}