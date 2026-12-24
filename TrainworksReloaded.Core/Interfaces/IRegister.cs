using System.Diagnostics.CodeAnalysis;
using TrainworksReloaded.Core.Enum;

namespace TrainworksReloaded.Core.Interfaces
{
    /// <summary>
    /// A Register is a Service for looking up by either name or id certain game resources
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IRegister<T> : IRegisterableDictionary<T>
    {
        /// <summary>
        /// gets all stored identifiers of a given identifier type
        /// </summary>
        /// <param name="identifierType">The type of identifier to get</param>
        /// <returns>A list of all identifiers of the given type</returns>
        public List<string> GetAllIdentifiers(RegisterIdentifierType identifierType);

        /// <summary>
        /// Attempts to get a stored lookup item by identifier
        /// </summary>
        /// <remarks>
        /// DO NOT attempt to Harmony patch this method in any class that implements it.
        /// Lookup behavior should not be altered by downstream mods. If you have a use case
        /// that needs support—or believe you found a bug—open an issue in the
        /// Trainworks-Reloaded repository.
        /// <para>
        /// For post-initialization adjustments using the public API, use
        /// <c>Roundhouse.WhenReady</c> (see <see cref="Roundhouse"/>).
        /// </para>
        /// <para>
        /// When looking up identifiers by <c>RegisterIdentifierType.ReadableID</c> 
        /// use StringExtensions functions to form the fully qualified ID
        /// i.e <c>MyPluginInfo.PLUGIN_GUID.GetId(TemplateConstants.[TYPE], "MyItemsId")</c>
        /// </para>
        /// </remarks>
        /// <param name="identifier">The identifier of the item to lookup</param>
        /// <param name="identifierType">The type of identifier to lookup</param>
        /// <param name="lookup">The item if found</param>
        /// <param name="IsModded">Whether the item is modded</param>
        public bool TryLookupIdentifier(
            string identifier,
            RegisterIdentifierType identifierType,
            [NotNullWhen(true)] out T? lookup,
            [NotNullWhen(true)] out bool? IsModded
        );
    }
}
