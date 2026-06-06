using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using SystemMonitor.Core.Interfaces;

namespace SystemMonitor.ConsoleApp.Services
{
    public class MonitoringService : BackgroundService
    {
        private readonly ISystemMetricsProvider _metricsProvider;
        private readonly IEnumerable<IMonitorPlugin> _plugins;
        private readonly ILogger<MonitoringService> _logger;
        private readonly int _intervalSeconds;

        public MonitoringService(
            ISystemMetricsProvider metricsProvider, 
            IEnumerable<IMonitorPlugin> plugins, 
            IConfiguration configuration,
            ILogger<MonitoringService> logger)
        {
            _metricsProvider = metricsProvider;
            _plugins = plugins;
            _logger = logger;
            _intervalSeconds = configuration.GetValue<int>("Monitoring:IntervalSeconds", 5);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("System Monitor Service starting. Interval: {interval}s", _intervalSeconds);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    //Retrieve Metrics
                    var metrics = await _metricsProvider.GetMetricsAsync(stoppingToken);

                    //Output to Console
                    Console.WriteLine($"[{metrics.Timestamp:HH:mm:ss}] CPU: {metrics.CpuPercent,5:F1}% | RAM: {metrics.RamUsedMb,7:F0} / {metrics.RamTotalMb,7:F0} MB | Disk: {metrics.DiskUsedMb,7:F0} / {metrics.DiskTotalMb,7:F0} MB");

                    //Broadcast to Plugins safely
                    foreach (var plugin in _plugins)
                    {
                        try
                        {
                            await plugin.ExecuteAsync(metrics, stoppingToken);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Plugin {PluginName} encountered an error during execution.", plugin.Name);
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Critical error retrieving system metrics.");
                }

                // Wait for the configured interval before the next poll
                await Task.Delay(TimeSpan.FromSeconds(_intervalSeconds), stoppingToken);
            }
        }
    }
}