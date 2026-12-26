using TrainworksReloaded.Core.Interfaces;
using UnityEngine;

namespace TrainworksReloaded.Base.Map
{
    internal class RewardNodeDataFactory : IFactory<MapNodeData>
    {
        public string FactoryKey => "reward";

        public MapNodeData? GetValue()
        {
            return ScriptableObject.CreateInstance<RewardNodeData>();
        }
    }
}
