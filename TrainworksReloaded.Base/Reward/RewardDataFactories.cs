using System;
using System.Collections.Generic;
using System.Text;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;

namespace TrainworksReloaded.Base.Reward
{
    internal class CardPoolRewardDataFactory : IFactory<RewardData>
    {
        public string FactoryKey => "card_pool";

        public RewardData? GetValue()
        {
            return ScriptableObject.CreateInstance<CardPoolRewardData>();
        }
    }

    internal class CardRewardDataFactory : IFactory<RewardData>
    {
        public string FactoryKey => "card";

        public RewardData? GetValue()
        {
            return ScriptableObject.CreateInstance<CardRewardData>();
        }
    }

    internal class DraftRewardDataFactory : IFactory<RewardData>
    {
        public string FactoryKey => "draft";

        public RewardData? GetValue()
        {
            return ScriptableObject.CreateInstance<DraftRewardData>();
        }
    }

    internal class EnhancerRewardDataFactory : IFactory<RewardData>
    {
        public string FactoryKey => "enhancer";

        public RewardData? GetValue()
        {
            return ScriptableObject.CreateInstance<EnhancerRewardData>();
        }
    }

    internal class GoldRewardDataFactory : IFactory<RewardData>
    {
        public string FactoryKey => "gold";

        public RewardData? GetValue()
        {
            return ScriptableObject.CreateInstance<GoldRewardData>();
        }
    }

    internal class HealthRewardDataFactory : IFactory<RewardData>
    {
        public string FactoryKey => "health";

        public RewardData? GetValue()
        {
            return ScriptableObject.CreateInstance<HealthRewardData>();
        }
    }

    internal class PurgeRewardDataFactory : IFactory<RewardData>
    {
        public string FactoryKey => "purge";

        public RewardData? GetValue()
        {
            return ScriptableObject.CreateInstance<PurgeRewardData>();
        }
    }

    internal class RelicDraftRewardDataFactory : IFactory<RewardData>
    {
        public string FactoryKey => "relic_draft";

        public RewardData? GetValue()
        {
            return ScriptableObject.CreateInstance<RelicDraftRewardData>();
        }
    }

    internal class RelicRewardDataFactory : IFactory<RewardData>
    {
        public string FactoryKey => "relic";

        public RewardData? GetValue()
        {
            return ScriptableObject.CreateInstance<RelicRewardData>();
        }
    }
}
