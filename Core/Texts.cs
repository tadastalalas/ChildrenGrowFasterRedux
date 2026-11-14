using TaleWorlds.Localization;

namespace ChildrenGrowFasterRedux.Core;

internal static class Texts
{
    #region Settings
    public static readonly TextObject ModName = new(Ids.ModName);
    #endregion

    internal static class Ids
    {
        #region Settings
        public const string ModName = "{=CGFR_YYayWvdK}Children Grow Faster Redux";
        public const string GroupGrowthRate = "{=CGFR_5GjemDpY}Children Growth Rate Settings";
        public const string GrowthRate = "{=CGFR_xpz8K0H5}Growth Rate";
        public const string GrowthRateHint = "{=CGFR_1ZWhgRlk}Children growth rate. 1 = normal rate; 2 = twice as fast; 3 = three times as fast growth rate and so on. Values below 1 slow growth down. [Default: 2]";
        public const string AffectOnlyPlayerClanChildren = "{=CGFR_xJ1yLMuy}Affect Player Clan Children Only";
        public const string AffectOnlyPlayerClanChildrenHint = "{=CGFR_IOUT6bW1}Mod only affects growth rate of player clan children. If Affect Player Children Only below option is also enabled, then this option will not work. Ignored when Affect Everyone is enabled. [Default: false]";
        public const string AffectOnlyPlayerChildren = "{=CGFR_88NRzszQ}Affect Player Children Only";
        public const string AffectOnlyPlayerChildrenHint = "{=CGFR_s9e0XtHk}Mod only affects growth rate of player children. Ignored when Affect Everyone is enabled. [Default: false]";
        public const string DoChildGrowToAdultInstantly = "{=CGFR_MYAPs8YR}Instant Children Growth";
        public const string DoChildGrowToAdultInstantlyHint = "{=CGFR_vMl3gSRM}Children will grow to adulthood instantly. [Default: false]";
        public const string AffectEveryone = "{=CGFR_fdWNNbDe}Affect Everyone";
        public const string AffectEveryoneHint = "{=CGFR_XFONu6ZR}Growth rate affects ALL children AND all adults (overrides the Player/Clan-only toggles for children). Use 'Exclude Main Hero From Adult Aging' below to protect the main hero. [Default: false]";
        public const string ExcludeMainHeroFromAdultAging = "{=CGFR_kYpzWk1A}Exclude Main Hero From Adult Aging";
        public const string ExcludeMainHeroFromAdultAgingHint = "{=CGFR_qJk7L9rN}When Affect Everyone is enabled, exclude the main hero from accelerated aging. [Default: false]";
        public const string GroupPregnancyDuration = "{=CGFR_vF2aVt8N}Pregnancy Duration (Harmony Patch)";
        public const string EnablePregnancyDuration = "{=CGFR_daNt7nlf}Enable Adjustable Pregnancy Duration";
        public const string EnablePregnancyDurationHint = "{=CGFR_WcwRhJm0}Must be enabled for the below slider to work. This feature applies a Harmony Postfix patch to DefaultPregnancyModel.PregnancyDurationInDays so please check with your other mods that adjust pregnancy duration before enabling it. [Default: false]";
        public const string AdjustPregnancyDuration = "{=CGFR_yvgrrQcd}Adjust Pregnancy Duration";
        public const string AdjustPregnancyDurationHint = "{=CGFR_DlU01AjN}Adjust the number of days it takes for children to be born. [Default: 36]";
        public const string GroupTechnical = "{=CGFR_Tq4nW8z}Technical settings";
        public const string LoggingEnabled = "{=CGFR_hR2mK7d}Logging for debugging";
        public const string LoggingEnabledHint = "{=CGFR_b9XvLp3}Logging for debugging (English only). [Default: disabled]";
        #endregion
    }
}
