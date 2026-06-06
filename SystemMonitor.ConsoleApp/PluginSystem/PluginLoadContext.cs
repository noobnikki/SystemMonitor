using System.Reflection;
using System.Runtime.Loader;

namespace SystemMonitor.ConsoleApp.PluginSystem
{
    public class PluginLoadContext : AssemblyLoadContext
    {
        private readonly AssemblyDependencyResolver _resolver;
        private readonly string _sharedAssemblyName = "SystemMonitor.Core";

        public PluginLoadContext(string pluginPath) : base(isCollectible: true)
        {
            _resolver = new AssemblyDependencyResolver(pluginPath);
        }

        protected override Assembly? Load(AssemblyName assemblyName)
        {
            // Unify the shared contract assembly with the host's context.
            if (assemblyName.Name != null && assemblyName.Name.Equals(_sharedAssemblyName, StringComparison.OrdinalIgnoreCase))
            {
                return null; // Returning null forces fallback to the default context
            }

            string? assemblyPath = _resolver.ResolveAssemblyToPath(assemblyName);
            if (assemblyPath != null)
            {
                return LoadFromAssemblyPath(assemblyPath);
            }

            return null;
        }

        protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
        {
            string? libraryPath = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
            if (libraryPath != null)
            {
                return LoadUnmanagedDllFromPath(libraryPath);
            }

            return IntPtr.Zero;
        }
    }
}