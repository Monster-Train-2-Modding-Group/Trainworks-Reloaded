namespace TrainworksReloaded.Core.Interfaces
{
    /// <summary>
    /// Object to finalize (wire) GameObjects along with their dependant data.
    /// </summary>
    /// <remarks>
    /// You may not attempt to Harmony patch any functions of any class implementing this interface
    /// Classes implementing this interface in this library are not part of the public API (hence are internal)
    /// <para>
    /// Do not attempt to use Reflection to Harmony Patch any methods of a class implementating this interface.
    /// </para>
    /// <para>
    /// For post-initialization adjustments to any GameData defined within your mod using the public API, use
    /// <c>Roundhouse.WhenReady</c> (see <see cref="Roundhouse"/>).
    /// </para>
    /// </remarks>
    public interface IDataFinalizer
    {
        /// <remarks>
        /// DO NOT attempt to HarmonyPatch this method in any class that implements it.
        /// <para>
        /// For post-initialization adjustments using the public API, use
        /// <c>Roundhouse.WhenReady</c> (see <see cref="Roundhouse"/>).
        /// </para>
        /// </remarks>
        public void FinalizeData();
    }
}
