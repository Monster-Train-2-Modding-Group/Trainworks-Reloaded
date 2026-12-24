using Microsoft.Extensions.Configuration;

namespace TrainworksReloaded.Core.Interfaces
{
    /// <summary>
    /// Object to associate GameData with its configuration. Do not access objects on this class as it is internal to the framework.
    /// Objects are deleted as they are processed.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IDefinition<T>
    {
        public string Key { get; }
        public string Id { get; }
        public T Data { get; }
        public IConfiguration Configuration { get; }
        public bool IsModded { get; }
    }
}
