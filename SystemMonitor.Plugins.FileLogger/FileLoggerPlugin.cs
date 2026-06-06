using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;
using Microsoft.Extensions.Configuration;

namespace SystemMonitor.Plugins.FileLogger
{
    public class FileLoggerPlugin : IMonitorPlugin
    {
        public string Name => "Local File Logger";
        private string _logFilePath = null!;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public Task InitializeAsync(IConfiguration configuration)
        {
            _logFilePath = configuration.GetValue<string>("Plugins:FileLogger:FilePath") ?? "system_metrics.log";
            return Task.CompletedTask;
        }

        public async Task ExecuteAsync(SystemMetrics metrics, CancellationToken cancellationToken)
        {
            string logLine = $"{metrics.Timestamp:o} | CPU: {metrics.CpuPercent:F2}% | RAM: {metrics.RamUsedMb:F0}MB | Disk: {metrics.DiskUsedMb:F0}MB{Environment.NewLine}";

            await _semaphore.WaitAsync(cancellationToken);
            try
            {
                // Asynchronous append prevents blocking the main execution thread
                await File.AppendAllTextAsync(_logFilePath, logLine, cancellationToken);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public void Dispose()
        {
            _semaphore?.Dispose();
        }
    }
}