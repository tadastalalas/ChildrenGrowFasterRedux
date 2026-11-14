using System;

namespace ChildrenGrowFasterRedux.Data;

// Shape of ModConfiguration.xml and the only place where defaults and ranges live (MCMSettings uses them too).
public class ModConfiguration
{
    public const float GrowthRateDefault = 2.0f;
    public const float GrowthRateMin = 0.1f;
    public const float GrowthRateMax = 100.0f;
    public const bool AffectOnlyPlayerClanChildrenDefault = false;
    public const bool AffectOnlyPlayerChildrenDefault = false;
    public const bool DoChildGrowToAdultInstantlyDefault = false;
    public const bool AffectEveryoneDefault = false;
    public const bool ExcludeMainHeroFromAdultAgingDefault = false;
    public const bool EnablePregnancyDurationDefault = false;
    public const int AdjustPregnancyDurationDefault = 36;
    public const int AdjustPregnancyDurationMin = 1;
    public const int AdjustPregnancyDurationMax = 100;
    public const bool LoggingEnabledDefault = false;

    public ChildrenGrowthRateSettingsSection ChildrenGrowthRateSettings { get; set; } = new();

    public PregnancyDurationSettingsSection PregnancyDurationSettings { get; set; } = new();

    // Always the last section.
    public TechnicalSettingsSection TechnicalSettings { get; set; } = new();

    internal void Clamp()
    {
        float growthRate = ChildrenGrowthRateSettings.GrowthRate;
        ChildrenGrowthRateSettings.GrowthRate = float.IsNaN(growthRate) ? GrowthRateDefault : Math.Min(Math.Max(growthRate, GrowthRateMin), GrowthRateMax);

        PregnancyDurationSettings.AdjustPregnancyDuration = Math.Min(Math.Max(PregnancyDurationSettings.AdjustPregnancyDuration, AdjustPregnancyDurationMin), AdjustPregnancyDurationMax);
    }

    public class ChildrenGrowthRateSettingsSection
    {
        public float GrowthRate { get; set; } = GrowthRateDefault;
        public bool AffectOnlyPlayerClanChildren { get; set; } = AffectOnlyPlayerClanChildrenDefault;
        public bool AffectOnlyPlayerChildren { get; set; } = AffectOnlyPlayerChildrenDefault;
        public bool DoChildGrowToAdultInstantly { get; set; } = DoChildGrowToAdultInstantlyDefault;
        public bool AffectEveryone { get; set; } = AffectEveryoneDefault;
        public bool ExcludeMainHeroFromAdultAging { get; set; } = ExcludeMainHeroFromAdultAgingDefault;
    }

    public class PregnancyDurationSettingsSection
    {
        public bool EnablePregnancyDuration { get; set; } = EnablePregnancyDurationDefault;
        public int AdjustPregnancyDuration { get; set; } = AdjustPregnancyDurationDefault;
    }

    public class TechnicalSettingsSection
    {
        // Always the last entry.
        public bool LoggingEnabled { get; set; } = LoggingEnabledDefault;
    }
}
