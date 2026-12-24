namespace TrainworksReloaded.Core.Enum
{
    public enum RegisterIdentifierType
    {
        /// <summary>
        /// ReadableID means human readable id. Note that IDs are internal to the framework
        /// </summary>
        /// <remarks>
        /// To form a ReadableID <see cref="TrainworksReloaded.Base.StringExtensions.GetId."/>
        /// You want to do <c>MyPluginInfo.PLUGIN_GUID.GetId([template constants type], "MyId"</c> <see cref="TrainworksReloaded.Base.TemplateConstants"/>
        /// </remarks>
        ReadableID,
        /// <summary>
        /// Internal GUID. These are not human readable and used internally by the game and its save data.
        /// </summary>
        GUID
    }
}
