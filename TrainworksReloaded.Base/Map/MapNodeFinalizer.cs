using HarmonyLib;
using Malee;
using System.Collections.Generic;
using System.Linq;
using TrainworksReloaded.Base.Extensions;
using TrainworksReloaded.Core.Interfaces;
using UnityEngine;
using static ShinyShoe.Audio.CoreSoundEffectData;
using static TrainworksReloaded.Base.Extensions.ParseReferenceExtensions;

namespace TrainworksReloaded.Base.Map
{
    internal class MapNodeFinalizer : IDataFinalizer
    {
        private readonly IModLogger<MapNodeFinalizer> logger;
        private readonly ICache<IDefinition<MapNodeData>> cache;
        private readonly IRegister<Sprite> spriteRegister;
        private readonly IRegister<GameObject> gameObjectRegister;
        private readonly IRegister<MapNodeData> mapNodeRegister;
        private readonly IRegister<SoundCueDefinition> soundCueRegister;

        public MapNodeFinalizer(
            IModLogger<MapNodeFinalizer> logger,
            ICache<IDefinition<MapNodeData>> cache,
            IRegister<Sprite> spriteRegister,
            IRegister<GameObject> gameObjectRegister,
            IRegister<MapNodeData> mapNodeRegister,
            IRegister<SoundCueDefinition> soundCueRegister
        )
        {
            this.logger = logger;
            this.cache = cache;
            this.spriteRegister = spriteRegister;
            this.gameObjectRegister = gameObjectRegister;
            this.mapNodeRegister = mapNodeRegister;
            this.soundCueRegister = soundCueRegister;
        }

        public void FinalizeData()
        {
            foreach (var definition in cache.GetCacheItems())
            {
                FinalizeMapData(definition);
            }
            cache.Clear();
        }

        /// <summary>
        /// Finalize Card Definitions
        /// Handles Data to avoid lookup looks for names and ids
        /// </summary>
        /// <param name="definition"></param>
        private void FinalizeMapData(IDefinition<MapNodeData> definition)
        {
            var configuration = definition.Configuration;
            var data = definition.Data;
            var key = definition.Key;

            logger.Log(LogLevel.Info, $"Finalizing Map Node Data {definition.Key} {definition.Id} path: {configuration.GetPath()}...");

            var sprite = configuration.GetSection("map_icon").ParseReference();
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
                AccessTools.Field(typeof(MapNodeData), "mapIcon").SetValue(data, spriteLookup);
            }

            var sprite2 = configuration.GetSection("minimap_icon").ParseReference();
            if (
                sprite2 != null
                && spriteRegister.TryLookupId(
                    sprite2.ToId(key, TemplateConstants.Sprite),
                    out var spriteLookup2,
                    out var _,
                    sprite2.context
                )
            )
            {
                AccessTools.Field(typeof(MapNodeData), "minimapIcon").SetValue(data, spriteLookup2);
            }

            var gameobject = configuration.GetSection("prefab").ParseReference();
            if (
                gameobject != null
                && gameObjectRegister.TryLookupId(
                    gameobject.ToId(key, TemplateConstants.GameObject, TemplateConstants.SubtemplateGameObjectMapNodeIcon),
                    out var objectLookup,
                    out var _,
                    gameobject.context
                )
            )
            {
                var icon = objectLookup.GetComponent<MapNodeIcon>();
                AccessTools.Field(typeof(MapNodeData), "mapIconPrefab").SetValue(data, icon);
            }

            var mapNodes = new List<MapNodeData>();
            var mapNodeReferences = configuration.GetDeprecatedSection("ignore_if_present", "ignore_if_nodes_present")
                .GetChildren()
                .Select(x => x.ParseReference())
                .Where(x => x != null)
                .Cast<ReferencedObject>();
            foreach (var reference in mapNodeReferences)
            {
                if (mapNodeRegister.TryLookupId(
                        reference.ToId(key, TemplateConstants.MapNode),
                        out var mapLookup,
                        out var _,
                        reference.context
                    )
                )
                {
                    mapNodes.Add(mapLookup);
                }
            }
            AccessTools.Field(typeof(MapNodeData), "ignoreIfNodesPresent").SetValue(data, mapNodes);

            var mapPoolReferences = configuration.GetDeprecatedSection("map_pools", "pools")
                .GetChildren()
                .Select(x => x.ParseReference())
                .Where(x => x != null)
                .Cast<ReferencedObject>();
            foreach (var mapPoolReference in mapPoolReferences)
            {
                if (mapNodeRegister.TryLookupName(
                        mapPoolReference.ToId(key, TemplateConstants.MapNode),
                        out var mapLookup,
                        out var _,
                        mapPoolReference.context
                    )
                    // MapNodeBucketContainer is handled much later in initialization steps.
                    && mapLookup is RandomMapDataContainer mapContainer
                )
                {
                    var mapData =
                        (ReorderableArray<MapNodeData>)
                            AccessTools
                                .Field(typeof(RandomMapDataContainer), "mapNodeDataList")
                                .GetValue(mapContainer);
                    // Shouldn't be null, but just in case.
                    mapData?.Add(data);
                }
            }

            var sfxCue = data.GetNodeSelectedSfxCue() ?? "";
            var sfxCueReference = configuration.GetDeprecatedSection("node_selection_cue", "node_selected_sfx_cue").ParseReference();
            if (sfxCueReference != null)
            {
                if (soundCueRegister.TryLookupName(sfxCueReference.ToId(key, TemplateConstants.SoundCueDefinition), out var sound, out var _, sfxCueReference.context))
                    sfxCue = sound.Name;
            }
            AccessTools.Field(typeof(MapNodeData), "nodeSelectedSfxCue").SetValue(data, sfxCue);
        }
    }
}
