namespace SystemMonitor.Core.Models
{
    public record SystemMetrics(
        double CpuPercent,
        double RamUsedMb,
        double RamTotalMb,
        double DiskUsedMb,
        double DiskTotalMb,
        DateTimeOffset Timestamp
    );
}