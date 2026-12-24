using Microsoft.Extensions.Configuration;
using System.Reflection;
using UnityEngine;

namespace TrainworksReloaded.Core.Impl
{
    public class PluginDefinition
    {
        /// <summary>
        /// Configuration object associated with the Plugin.
        /// </summary>
        public IConfiguration Configuration { get; internal set; }
        /// <summary>
        /// Asset Directories associated with the plugin.
        /// </summary>
        public List<string> AssetDirectories { get; } = [];
        /// <summary>
        /// The Assembly associated with the Plugin.
        /// </summary>
        public Assembly? Assembly { get; internal set; }

        public PluginDefinition(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public string? GetAssetDirectory()
        {
            return AssetDirectories.Count == 0 ? null : AssetDirectories[0];
        }
    }
}
