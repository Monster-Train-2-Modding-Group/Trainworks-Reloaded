using HarmonyLib;
using Malee;
using SimpleInjector;
using TrainworksReloaded.Base.Card;
using TrainworksReloaded.Base.CardUpgrade;
using TrainworksReloaded.Base.Class;
using TrainworksReloaded.Base.Enums;
using TrainworksReloaded.Base.Localization;
using TrainworksReloaded.Base.Map;
using TrainworksReloaded.Base.Prefab;
using TrainworksReloaded.Base.Relic;
using TrainworksReloaded.Base.Scenarios;
using TrainworksReloaded.Base.Sound;
using TrainworksReloaded.Base.Tooltips;
using TrainworksReloaded.Core;
using TrainworksReloaded.Core.Impl;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;

namespace TrainworksReloaded.Plugin.Patches
{
    [HarmonyPatch(typeof(AssetLoadingManager), "Start")]
    class InitializationPatch
    {
        public static void Postfix(AssetLoadingData ____assetLoadingData)
        {
            var timestamp = DateTime.UtcNow.ToString("HH:mm:ss.ffffff");
            Plugin.Logger.LogInfo($"[{timestamp}] [InitializationPatch] Starting TrainworksReloaded initialization...");

            var container = Railend.ActuallyGetContainerAndInitialize();
            InitializePatches(container);

            var logger = container.GetInstance<IModLogger<InitializationPatch>>();

            //we add custom card pool so that the modded card data is loaded.
            var moddedPool = container.GetInstance<CardDataRegister>().CustomCardPool;
            ____assetLoadingData.CardPoolsAll.Add(moddedPool);

            var classRegister = container.GetInstance<ClassDataRegister>();
            var cardPoolRegister = container.GetInstance<CardPoolRegister>();

            var moddedClasses = classRegister.Values;
            var classDatas =
                (List<ClassData>)
                    AccessTools
                        .Field(typeof(BalanceData), "classDatas")
                        .GetValue(____assetLoadingData.BalanceData);
            classDatas.AddRange(moddedClasses);
            logger.Log(LogLevel.Info, $"Added {classRegister.Values.Count} custom classes");

            //handle map data
            logger.Log(LogLevel.Info, "Processing map data...");
            var mapDelegator = container.GetInstance<MapNodeDelegator>();
            var runDataDictionary = new Dictionary<string, RunData>
            {
                { "primary", ____assetLoadingData.BalanceData.GetRunData(false, false, false) },
                { "first_time", ____assetLoadingData.BalanceData.GetRunData(true, false, false) },
                { "endless", ____assetLoadingData.BalanceData.GetRunData(false, true, false) },
                { "soul_savior", ____assetLoadingData.BalanceData.GetRunData(false, false, true) }
            };

            foreach (var kvp in runDataDictionary)
            {
                var runDataKey = kvp.Key;
                var bucketLists =
                    (ReorderableArray<MapNodeBucketList>)
                        AccessTools
                            .Field(typeof(RunData), "mapNodeBucketLists")
                            .GetValue(kvp.Value);

                if (bucketLists == null)
                    continue;

                foreach (var bucketList in bucketLists)
                {
                    foreach (var bucket in bucketList.BucketList)
                    {
                        var bucketId = (string)
                            AccessTools
                                .Field(typeof(MapNodeBucketContainer), "id")
                                .GetValue(bucket);

                        if (
                            mapDelegator.MapBucketToData.TryGetValue(
                                new MapNodeKey(runDataKey, bucketId),
                                out var values
                            )
                        )
                        {
                            var bucketDataList =
                                (ReorderableArray<MapNodeBucketData>)
                                    AccessTools
                                        .Field(
                                            typeof(MapNodeBucketContainer),
                                            "mapNodeBucketContainerList"
                                        )
                                        .GetValue(bucket);

                            foreach (var bucketData in bucketDataList)
                            {
                                bucketData.MapNodes.AddRange(values);
                            }
                            logger.Log(LogLevel.Debug, $"Added {values.Count} map nodes to bucket: {bucketId} in {runDataKey}");
                        }
                    }
                }
            }
            mapDelegator.MapBucketToData.Clear();

            var scenarioDelegator = container.GetInstance<ScenarioDelegator>();
            foreach (var scenarioEntry in scenarioDelegator.Scenarios)
            {
                var distance = scenarioEntry.Distance;
                var runType = scenarioEntry.RunType;
                var scenario = scenarioEntry.Scenario;

                var runData = runDataDictionary[runType];
                if (runData == null)
                {
                    logger.Log(LogLevel.Warning, $"For scenario {scenario.name} could not find run type: {runType} valid runTypes are first_time, primary, and endless ignoring...");
                    continue;
                }

                var distanceData = runData.GetDistanceData(distance);
                if (distanceData == null)
                {
                    logger.Log(LogLevel.Warning, $"For scenario {scenario.name} could not find NodeDistanceData for distance: {distance} in run_type: {runType} ignoring...");
                    continue;
                }

                var distanceScenarios = (List<ScenarioData>)AccessTools.Field(typeof(NodeDistanceData), "battleDatas").GetValue(distanceData);
                distanceScenarios.Add(scenario);
                logger.Log(LogLevel.Info, $"Added scenario {scenario.name} to {distance} and run_type {runType} successfully.");
            }
            logger.Log(LogLevel.Info, "Map data processing complete");


            var delegator = container.GetInstance<GlobalSoundCueDelegator>();
            var soundRegister = container.GetInstance<SoundCueRegister>();
            soundRegister.RegisterGlobalSoundEffects(delegator.GetSounds());
            logger.Log(LogLevel.Info, $"Added {delegator.GetSounds().Count} new global sounds.");

            //Run finalization steps to populate data that requires all other data to be loaded first
            logger.Log(LogLevel.Info, "Running finalization steps...");
            var finalizer = container.GetInstance<Finalizer>();
            finalizer.FinalizeData();

            // Compute the Banner-ed reward replacement pools.
            var megaPool = cardPoolRegister.GetValueOrDefault("MegaPool");
            Dictionary<ClassData, List<CardData>> classDraftableCards = [];
            if (megaPool != null)
            {
                HashSet<CardData> allCards = [];
                megaPool.CollectAllCards(allCards);
                HashSet<CardData> moddedCards = [];
                moddedPool.CollectAllCards(moddedCards);

                IEnumerable<CardData> moddedMegaPoolCards = allCards.Intersect(moddedCards);
                foreach (CardData card in moddedMegaPoolCards)
                {
                    var clan = card.GetLinkedClass();
                    if (clan == null || card.IsBannerUnit())
                        continue;
                    if (!classDraftableCards.ContainsKey(clan))
                    {
                        classDraftableCards[clan] = [];
                    }
                    classDraftableCards[clan].Add(card);
                }
                foreach (var (clan, cardPool) in classDraftableCards)
                {
                    var clanCardPool = cardPoolRegister.GetBannerReplacementPool(clan.name);
                    if (clanCardPool == null)
                    {
                        logger.Log(LogLevel.Warning, "Clan doesn't have a Banner Replacement Pool registered, this shouldn't happen for modded clans.");
                        continue;
                    }
                    var arrayField = (ReorderableArray<CardData>) AccessTools.Field(typeof(CardPool), "cardDataList").GetValue(clanCardPool);
                    foreach (var card in cardPool)
                        arrayField.Add(card);
                }
            }

            // Setup Cards that resolve simulataneously on unplayed.
            var cardsThatResolveSimultaneouslyOnUnplayed = cardPoolRegister.GetValueOrDefault("CardsThatResolveSimultaneouslyOnUnplayed");
            var balanceData = ____assetLoadingData.BalanceData;
            var resolveCards = AccessTools.Field(typeof(BalanceData), "cardsThatResolveSimultaneouslyOnUnplayed").GetValue(balanceData) as List<CardData>;
            var set = new HashSet<CardData>();
            cardsThatResolveSimultaneouslyOnUnplayed!.CollectAllCards(set);
            resolveCards!.AddRange(set);

            //Load localization at this time
            logger.Log(LogLevel.Info, "Loading localization data...");
            var languageSource = container.GetInstance<LanguageSourceRegister>();
            languageSource.LoadData();
            var localization = container.GetInstance<CustomLocalizationTermRegistry>();
            localization.LoadData();
            logger.Log(LogLevel.Info, "Localization data loaded");

            //Add replacement strings
            logger.Log(LogLevel.Info, "Loading replacement strings...");
            var replacementStringRegistry = container.GetInstance<ReplacementStringRegistry>();
            replacementStringRegistry.LoadData();
            logger.Log(LogLevel.Info, "Replacement strings loaded");

            logger.Log(LogLevel.Info, "Ready! Now running post finalizers!");
            foreach (var action in Railend.GetPostFinalizerActions())
            {
                action(container);
            }

            Plugin.AuditFrameworkPatches();

            logger.Log(LogLevel.Info, "TrainworksReloaded initialization complete!");
        }

        private static void InitializePatches(Container container)
        {
            RunSetupScreenPatches.container = container;
            ClassCardStylePatch.delegator = container.GetInstance<ClassCardStyleDelegator>();
            TooltipDesignerPatch.delegator = container.GetInstance<TooltipDesignDataDelegator>();
        }
    }
}
