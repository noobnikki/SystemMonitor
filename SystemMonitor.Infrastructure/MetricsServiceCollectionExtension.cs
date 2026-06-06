using Microsoft.Extensions.DependencyInjection;
using System.Runtime.InteropServices;
using SystemMonitor.Core.Interfaces;
using SystemMonitor.Infrastructure.Providers;

namespace SystemMonitor.Infrastructure
{
    public static class MetricsServiceCollectionExtensions
    {
        public static IServiceCollection AddSystemMetricsProvider(this IServiceCollection services)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                services.AddSingleton<ISystemMetricsProvider, WindowsMetricsProvider>();
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                services.AddSingleton<ISystemMetricsProvider, LinuxMetricsProvider>();
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                throw new NotImplementedException("macOS native provider requires Mach kernel bindings.");
            }
            else
            {
                throw new PlatformNotSupportedException("Operating system not supported for telemetry.");
            }
            
            return services;
        }
    }
}