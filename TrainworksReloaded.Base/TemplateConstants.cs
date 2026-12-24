using static RimLight;

namespace TrainworksReloaded.Base
{
    /// <summary>
    /// A set of constants for referring to various GameData objects
    /// </summary>
    /// <remarks>
    /// Do not assume a GameData's ID. IDs are internal to the framework.
    /// To get a fully qualified ID use <c>MyPluginInfo.PLUGIN_GUID.GetId(TemplateConstant.[Field], "IdOfThatType")</c>
    /// Do not simply compare if the ID EndsWith "IdOfThatType" you will cause mod collisions if two mods define an object with the same ID.
    /// </remarks>
    public static class TemplateConstants
    {
        public const string Effect = "Effect";
        public const string Upgrade = "Upgrade";
        public const string UpgradeMask = "UpgradeMask";
        public const string Class = "Class";
        public const string Card = "Card";
        public const string Vfx = "Vfx";
        public const string CardTrigger = "Trigger";
        public const string Trait = "Trait";
        public const string CharacterTrigger = "CTrigger";
        public const string RoomModifier = "RoomModifier";
        public const string CardPool = "CardPool";
        public const string RelicPool = "RelicPool";
        public const string EnhancerPool = "EnhancerPool";
        public const string RewardData = "RewardData";
        public const string MapNode = "MapNode";
        public const string Sprite = "Sprite";
        public const string GameObject = "GameObject";
        public const string StatusEffect = "StatusEffect";
        public const string CardTriggerEnum = "TriggerEnum";
        public const string CharacterTriggerEnum = "CTriggerEnum";
        public const string TargetModeEnum = "TargetModeEnum";
        public const string RelicData = "RelicData";
        public const string RelicEffectData = "RelicEffectData";
        public const string Character = "Character";
        public const string Chatter = "Chatter";
        public const string Subtype = "Subtype";
        public const string AdditionalTooltip = "AdditionalTooltip";
        public const string RelicEffectCondition = "RelicEffectCondition";
        public const string Scenario = "Scenario";
        public const string Background = "Background";
        public const string BossVariants = "BossVariants";
        public const string TrialList = "TrialList";
        public const string Trial = "Trial";
        public const string SkeletonData = "SkeletonData";
        public const string StatusEffectTriggerStageEnum = "StatusEffectTriggerStage";
        public const string ClassCardStyle = "ClassCardStyle";
        public const string TrackedValueTypeEnum = "TrackedValueTypeEnum";
        public const string AudioClip = "AudioClip";
        public const string SoundCueDefinition = "SoundCueDefinition";
        public const string PyreHeart = "PyreHeart";
        public const string SoulPool = "SoulPool";
        public const string Challenge = "Challenge";
        public const string StoryEvent = "StoryEvent";
        public const string StoryEventPool = "StoryEventPool";
        public const string AssetBundle = "AssetBundle";
        public const string TooltipDesignTypeEnum = "TooltipDesignTypeEnum";

        // Subtemplates
        // GameObject
        public const string SubtemplateGameObjectCharacterArt = "CharacterArt";
        public const string SubtemplateGameObjectCardArt = "CardArt";
        public const string SubtemplateGameObjectStoryArt = "StoryArt";
        public const string SubtemplateGameObjectMapNodeIcon = "MapNodeIcon";
        public const string SubtemplateGameObjectVfx = "VFX";
    }
}
