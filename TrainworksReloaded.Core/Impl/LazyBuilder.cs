using BepInEx.Logging;
using Microsoft.Extensions.Configuration;
using SimpleInjector;
using System;
using System.Reflection;
using TrainworksReloaded.Core.Interfaces;

namespace TrainworksReloaded.Core.Impl
{
    internal class LazyBuilder : ILazyBuilder
    {
        internal Dictionary<String, List<Action<IConfigurationBuilder>>> configActions = [];
        internal List<Action<Container>> containerActions = [];
        private ManualLogSource logger = Logger.CreateLogSource("LazyBuilder");

        public void Configure(string pluginId, Action<IConfigurationBuilder> action)
        {
            if (configActions.TryGetValue(pluginId, out var actions))
            {
                actions.Add(action);
            }
            else
            {
                configActions.Add(pluginId, [action]);
            }
        }

        public void ConfigureLoaders(Action<Container> action)
        {
            containerActions.Add(action);
        }

        public void Build(Container container)
        {
            //build atlas from configuration
            var atlas = new PluginAtlas();
            foreach (var key in configActions.Keys)
            {
                try
                {
                    var configuration = new ConfigurationBuilder();
                    var directory = new HashSet<string>();
                    Assembly? assembly = null;
                    foreach (var action in configActions[key])
                    {
                        var basePath = Path.GetDirectoryName(
                            action.Method.DeclaringType.Assembly.Location
                        );
                        directory.Add(basePath);
                        assembly = action.Method.DeclaringType.Assembly;
                        configuration.SetBasePath(basePath);
                        action(configuration);
                    }
                    var definition = new PluginDefinition(configuration.Build());
                    definition.AssetDirectories.AddRange(directory);
                    definition.Assembly = assembly;
                    atlas.PluginDefinitions.Add(key, definition);
                }
                catch (Exception ex)
                {
                    logger.LogError($"=============================================================");
                    logger.LogError($"[CATASTROPHIC] Mod at {key} failed to build due to exception.");
                    logger.LogError($"=============================================================");
                    logger.LogError(ex.ToString());
                }
            }
            container.RegisterInstance<PluginAtlas>(atlas);

            foreach (var action in containerActions)
            {
                try
                {
                    action(container);
                }
                catch (Exception ex)
                {
                    logger.LogError($"============================================================");
                    logger.LogError($"[CATASTROPHIC] Mod at {action.Method.DeclaringType.Assembly.GetName()} failed to load due to exception.");
                    logger.LogError($"============================================================");
                    logger.LogError(ex.ToString());
                }
            }
        }
    }
}
