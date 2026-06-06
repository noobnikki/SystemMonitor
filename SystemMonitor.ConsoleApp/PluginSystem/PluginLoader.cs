using System.Reflection;
using SystemMonitor.Core.Interfaces;

namespace SystemMonitor.ConsoleApp.PluginSystem
{
    public static class PluginLoader
    {
        public static IEnumerable<IMonitorPlugin> LoadPlugins(string pluginsDirectory)
        {
            var plugins = new List<IMonitorPlugin>();

            if (!Directory.Exists(pluginsDirectory)) return plugins;

            var pluginFiles = Directory.GetFiles(pluginsDirectory, "*.dll", SearchOption.AllDirectories);

            foreach (var pluginFile in pluginFiles)
            {
                if (pluginFile.Contains("SystemMonitor.Core") || pluginFile.Contains("SystemMonitor.ConsoleApp") || pluginFile.Contains("SystemMonitor.Infrastructure"))
                    continue;

                var loadContext = new SystemMonitor.ConsoleApp.PluginSystem.PluginLoadContext(pluginFile);
                var assembly = loadContext.LoadFromAssemblyName(new AssemblyName(Path.GetFileNameWithoutExtension(pluginFile)));

                var pluginTypes = assembly.GetTypes()
                    .Where(t => typeof(IMonitorPlugin).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                foreach (var type in pluginTypes)
                {
                    if (Activator.CreateInstance(type) is IMonitorPlugin pluginInstance)
                    {
                        plugins.Add(pluginInstance);
                    }
                }
            }

            return plugins;
        }
    }
}