namespace TrainworksReloaded.Core.Impl
{
    /// <summary>
    /// A Dictionary of all Loaded Plugins loaded by Trainworks.
    /// </summary>
    public class PluginAtlas
    {
        /// <summary>
        /// A Dictionary of PluginDefinitions a mapping of PluginGUID with its Definition.
        /// </summary>
        public Dictionary<string, PluginDefinition> PluginDefinitions { get; internal set; } = [];
    }
}
