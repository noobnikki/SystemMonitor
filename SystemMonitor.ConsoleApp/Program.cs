using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SystemMonitor.Infrastructure;
using SystemMonitor.ConsoleApp.PluginSystem;
using SystemMonitor.ConsoleApp.Services;

var builder = Host.CreateDefaultBuilder(args);

builder.ConfigureServices((hostContext, services) =>
{
    // Inject cross-platform metrics provider
    services.AddSystemMetricsProvider();

    // Load and register plugins dynamically
    string pluginDirectory = Path.Combine(AppContext.BaseDirectory, "Plugins");
    var loadedPlugins = PluginLoader.LoadPlugins(pluginDirectory);
    
    foreach (var plugin in loadedPlugins)
    {
        // Initialise each plugin with the host's configuration settings
        plugin.InitializeAsync(hostContext.Configuration).GetAwaiter().GetResult();
        services.AddSingleton(plugin);
    }

    // Register Background Service
    services.AddHostedService<MonitoringService>();
});

var host = builder.Build();
await host.RunAsync();