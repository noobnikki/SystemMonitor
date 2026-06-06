using System.Net.Http.Json;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;
using Microsoft.Extensions.Configuration;

namespace SystemMonitor.Plugins.RestApi
{
    public class RestApiPlugin : IMonitorPlugin
    {
        public string Name => "REST API Publisher";
        private HttpClient _httpClient = null!;
        private string _endpointUrl = null!;

        public Task InitializeAsync(IConfiguration configuration)
        {
            //URL is configurable via JSON settings
            _endpointUrl = configuration.GetValue<string>("Plugins:RestApi:EndpointUrl") 
                           ?? throw new ArgumentNullException("REST API endpoint URL is not configured in appsettings.json.");

            var handler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(5) // Prevents DNS staleness
            };
            
            _httpClient = new HttpClient(handler);
            return Task.CompletedTask;
        }

        public async Task ExecuteAsync(SystemMetrics metrics, CancellationToken cancellationToken)
        {
            // Exact JSON payload
            var payload = new 
            {
                cpu = Math.Round(metrics.CpuPercent, 2),
                ram_used = Math.Round(metrics.RamUsedMb, 2),
                disk_used = Math.Round(metrics.DiskUsedMb, 2)
            };

            var response = await _httpClient.PostAsJsonAsync(_endpointUrl, payload, cancellationToken);
            
            response.EnsureSuccessStatusCode();
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}