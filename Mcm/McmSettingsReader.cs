using ChildrenGrowFasterRedux.Core;
using ChildrenGrowFasterRedux.Data;

namespace ChildrenGrowFasterRedux.Mcm;

// Created by McmBridge.Load. Reads the live values, players change them in the middle of a game.
internal sealed class McmSettingsReader : McmBridge
{
    internal override bool HasSettings() => MCMSettings.Instance != null;

    internal override float GrowthRate() => MCMSettings.Instance?.GrowthRate ?? ModConfiguration.GrowthRateDefault;

    internal override bool AffectOnlyPlayerClanChildren() => MCMSettings.Instance?.AffectOnlyPlayerClanChildren ?? ModConfiguration.AffectOnlyPlayerClanChildrenDefault;

    internal override bool AffectOnlyPlayerChildren() => MCMSettings.Instance?.AffectOnlyPlayerChildren ?? ModConfiguration.AffectOnlyPlayerChildrenDefault;

    internal override bool DoChildGrowToAdultInstantly() => MCMSettings.Instance?.DoChildGrowToAdultInstantly ?? ModConfiguration.DoChildGrowToAdultInstantlyDefault;

    internal override bool AffectEveryone() => MCMSettings.Instance?.AffectEveryone ?? ModConfiguration.AffectEveryoneDefault;

    internal override bool ExcludeMainHeroFromAdultAging() => MCMSettings.Instance?.ExcludeMainHeroFromAdultAging ?? ModConfiguration.ExcludeMainHeroFromAdultAgingDefault;

    internal override bool EnablePregnancyDuration() => MCMSettings.Instance?.EnablePregnancyDuration ?? ModConfiguration.EnablePregnancyDurationDefault;

    internal override int AdjustPregnancyDuration() => MCMSettings.Instance?.AdjustPregnancyDuration ?? ModConfiguration.AdjustPregnancyDurationDefault;

    internal override bool LoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;
}
