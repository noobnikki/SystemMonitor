using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Core.Models;
using SystemMonitor.ConsoleApp.Services;

namespace SystemMonitor.Tests
{
    public class MonitoringServiceTests
    {
        [Fact]
        public async Task ExecuteAsync_ShouldCallProviderAndPlugins()
        {
            // 1. Arrange: Set up Mocks
            var mockProvider = new Mock<ISystemMetricsProvider>();
            var mockPlugin = new Mock<IMonitorPlugin>();
            var mockLogger = new Mock<ILogger<MonitoringService>>();
            
            // configuration (Set interval to 1 second)
            var inMemorySettings = new Dictionary<string, string?> { {"Monitoring:IntervalSeconds", "1"} };
            IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();

            // metrics to return
            var expectedMetrics = new SystemMetrics(50.0, 1024, 4096, 50000, 100000, DateTimeOffset.UtcNow);
            mockProvider.Setup(p => p.GetMetricsAsync(It.IsAny<CancellationToken>()))
                        .ReturnsAsync(expectedMetrics);

            var plugins = new List<IMonitorPlugin> { mockPlugin.Object };

            var service = new MonitoringService(mockProvider.Object, plugins, configuration, mockLogger.Object);

            // Start the service, wait briefly, then cancel it so it stops
            var cts = new CancellationTokenSource();
            var executeTask = service.StartAsync(cts.Token);
            
            await Task.Delay(1500);
            cts.Cancel();
            
            //Verify the mocks were called
            mockProvider.Verify(p => p.GetMetricsAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce , "Provider was never polled.");
            mockPlugin.Verify(plugin => plugin.ExecuteAsync(expectedMetrics, It.IsAny<CancellationToken>()), Times.AtLeastOnce, "Plugin was never executed.");
        }
    }
}