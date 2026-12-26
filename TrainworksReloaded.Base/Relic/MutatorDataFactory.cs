using TrainworksReloaded.Core.Interfaces;
using UnityEngine;

namespace TrainworksReloaded.Base.Relic
{
    internal class MutatorDataFactory : IFactory<RelicData>
    {
        public string FactoryKey => "mutator";

        public RelicData? GetValue()
        {
            return ScriptableObject.CreateInstance<MutatorData>();
        }
    }
}