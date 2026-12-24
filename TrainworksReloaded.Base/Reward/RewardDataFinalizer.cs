using HarmonyLib;
using MonoMod.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using TrainworksReloaded.Base.Extensions;
using TrainworksReloaded.Core.Extensions;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;
using static ShinyShoe.Audio.CoreSoundEffectData;

namespace TrainworksReloaded.Base.Reward
{
    internal class RewardDataFinalizer : IDataFinalizer
    {
        private readonly IModLogger<RewardDataFinalizer> logger;
        private readonly ICache<IDefinition<RewardData>> cache;
        private readonly IRegister<Sprite> spriteRegister;
        private readonly IRegister<RelicData> relicRegister;
        private readonly IRegister<SoundCueDefinition> soundCueRegister;
        private readonly Dictionary<string, RewardDataList> VanillaRewardLists = [];

        public RewardDataFinalizer(
            IModLogger<RewardDataFinalizer> logger,
            ICache<IDefinition<RewardData>> cache,
            IRegister<Sprite> spriteRegister,
            IRegister<RelicData> relicRegister,
            IRegister<SoundCueDefinition> soundCueRegister
        )
        {
            this.logger = logger;
            this.cache = cache;
            this.spriteRegister = spriteRegister;
            this.relicRegister = relicRegister;
            this.soundCueRegister = soundCueRegister;
            VanillaRewardLists.AddRange(Resources.FindObjectsOfTypeAll<RewardDataList>().ToDictionary(x => x.name, x => x));
        }

        public void FinalizeData()
        {
            foreach (var definition in cache.GetCacheItems())
            {
                FinalizeRewardData(definition);
            }
            cache.Clear();
        }

        /// <summary>
        /// Finalize Card Definitions
        /// Handles Data to avoid lookup looks for names and ids
        /// </summary>
        /// <param name="definition"></param>
        private void FinalizeRewardData(IDefinition<RewardData> definition)
        {
            var configuration = definition.Configuration;
            var data = definition.Data;
            var key = definition.Key;

            logger.Log(LogLevel.Info,
                $"Finalizing Reward Data {definition.Key} {definition.Id} path: {configuration.GetPath()}..."
            );

            var sprite = configuration.GetSection("sprite").ParseReference();
            if (
                sprite != null
                && spriteRegister.TryLookupId(
                    sprite.ToId(key, TemplateConstants.Sprite),
                    out var spriteLookup,
                    out var _,
                    sprite.context
                )
            )
            {
                AccessTools.Field(typeof(RewardData), "_rewardSprite").SetValue(data, spriteLookup);
            }

            var relicReference = configuration.GetSection("requires_relic").ParseReference();
            if (relicReference != null)
            {
                relicRegister.TryLookupName(
                    relicReference.ToId(key, TemplateConstants.RelicData),
                    out var relic,
                    out var _,
                    relicReference.context);
                AccessTools.Field(typeof(RewardData), "_requiresRelic").SetValue(data, relic);
            }

            var sfxCueReference = configuration.GetDeprecatedSection("collect_cue", "collect_sfx_cue").ParseReference();
            var sfxCue = data.CollectSFXCueName ?? "";
            if (sfxCueReference != null)
            {
                if (soundCueRegister.TryLookupName(sfxCueReference.ToId(key, TemplateConstants.SoundCueDefinition), out var sound, out var _, sfxCueReference.context))
                    sfxCue = sound.Name;
            }
            AccessTools.Field(typeof(RewardData), "_collectSFXCueName").SetValue(data, sfxCue);

            var storyReward = configuration.GetSection("is_story_reward").ParseBool() ?? false;
            if (storyReward)
            {
                VanillaRewardLists["AllStoryRewardsData"].Rewards.Add(data);
            }
        }
    }
}
