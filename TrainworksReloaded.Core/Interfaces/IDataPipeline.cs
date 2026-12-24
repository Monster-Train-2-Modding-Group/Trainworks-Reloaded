namespace TrainworksReloaded.Core.Interfaces
{
    /// <summary>
    /// A Data Pipeline service for processing content and storing in an IRegister service
    /// </summary>
    /// <remarks>
    /// You may not attempt to Harmony patch any functions of any class implementing this interface
    /// Classes implementing this interface in this library are not part of the public API (hence are internal)
    /// Do not attempt to use Reflection to Harmony Patch this class.
    /// </remarks>
    /// <typeparam name="T">Register type</typeparam>
    /// <typeparam name="U">GameData stored in register</typeparam>
    public interface IDataPipeline<T, U>
        where T : IRegister<U>
    {
        public List<IDefinition<U>> Run(T service);
    }
}
