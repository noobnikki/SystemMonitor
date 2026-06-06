using Microsoft.Extensions.Configuration;

namespace SystemMonitor.Core.Interfaces
{
    public interface IMonitorPlugin : IDisposable
    {
        string Name { get; }
        
        // Initialises the plugin, passing the host's configuration tree
        Task InitializeAsync(IConfiguration configuration);
        
        // Invoked on every polling interval
        Task ExecuteAsync(SystemMonitor.Core.Models.SystemMetrics metrics, CancellationToken cancellationToken);
    }
}