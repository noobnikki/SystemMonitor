namespace SystemMonitor.Core.Interfaces
{
    public interface ISystemMetricsProvider
    {
        Task<SystemMonitor.Core.Models.SystemMetrics> GetMetricsAsync(CancellationToken cancellationToken);
    }
}