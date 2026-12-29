using ChildrenGrowFasterRedux.Core;
using ChildrenGrowFasterRedux.Data;
using MCM.Abstractions.Attributes;
using MCM.Abstractions.Attributes.v2;
using MCM.Abstractions.Base.Global;

namespace ChildrenGrowFasterRedux.Mcm;

// Compiled into ChildrenGrowFasterRedux.MCM.dll (Mcm.targets), which is loaded only when MCM is active. MCM types belong only in this folder.
internal class MCMSettings : AttributeGlobalSettings<MCMSettings>
{
    // Released Id: changing it resets every player's saved settings.
    private const string SettingsId = "ChildrenGrowFasterRedux";
    private const string SaveFormat = "json2";
    private const string WholeNumberFormat = "0";
    private const string OneDecimalFormat = "0.0";

    public override string Id => SettingsId;

    public override string DisplayName => Texts.ModName.ToString();

    public override string FolderName => ModInfo.ModuleId;

    public override string FormatType => SaveFormat;

    [SettingPropertyFloatingInteger(Texts.Ids.GrowthRate, ModConfiguration.GrowthRateMin, ModConfiguration.GrowthRateMax, OneDecimalFormat, Order = 0, RequireRestart = false, HintText = Texts.Ids.GrowthRateHint)]
    [SettingPropertyGroup(Texts.Ids.GroupGrowthRate, GroupOrder = 0)]
    public float GrowthRate { get; set; } = ModConfiguration.GrowthRateDefault;

    [SettingPropertyBool(Texts.Ids.AffectOnlyPlayerClanChildren, Order = 1, RequireRestart = false, HintText = Texts.Ids.AffectOnlyPlayerClanChildrenHint)]
    [SettingPropertyGroup(Texts.Ids.GroupGrowthRate, GroupOrder = 0)]
    public bool AffectOnlyPlayerClanChildren { get; set; } = ModConfiguration.AffectOnlyPlayerClanChildrenDefault;

    [SettingPropertyBool(Texts.Ids.AffectOnlyPlayerChildren, Order = 2, RequireRestart = false, HintText = Texts.Ids.AffectOnlyPlayerChildrenHint)]
    [SettingPropertyGroup(Texts.Ids.GroupGrowthRate, GroupOrder = 0)]
    public bool AffectOnlyPlayerChildren { get; set; } = ModConfiguration.AffectOnlyPlayerChildrenDefault;

    [SettingPropertyBool(Texts.Ids.DoChildGrowToAdultInstantly, Order = 3, RequireRestart = false, HintText = Texts.Ids.DoChildGrowToAdultInstantlyHint)]
    [SettingPropertyGroup(Texts.Ids.GroupGrowthRate, GroupOrder = 0)]
    public bool DoChildGrowToAdultInstantly { get; set; } = ModConfiguration.DoChildGrowToAdultInstantlyDefault;

    [SettingPropertyBool(Texts.Ids.AffectEveryone, Order = 4, RequireRestart = false, HintText = Texts.Ids.AffectEveryoneHint)]
    [SettingPropertyGroup(Texts.Ids.GroupGrowthRate, GroupOrder = 0)]
    public bool AffectEveryone { get; set; } = ModConfiguration.AffectEveryoneDefault;

    [SettingPropertyBool(Texts.Ids.ExcludeMainHeroFromAdultAging, Order = 5, RequireRestart = false, HintText = Texts.Ids.ExcludeMainHeroFromAdultAgingHint)]
    [SettingPropertyGroup(Texts.Ids.GroupGrowthRate, GroupOrder = 0)]
    public bool ExcludeMainHeroFromAdultAging { get; set; } = ModConfiguration.ExcludeMainHeroFromAdultAgingDefault;

    [SettingPropertyBool(Texts.Ids.EnablePregnancyDuration, Order = 0, RequireRestart = false, HintText = Texts.Ids.EnablePregnancyDurationHint)]
    [SettingPropertyGroup(Texts.Ids.GroupPregnancyDuration, GroupOrder = 2)]
    public bool EnablePregnancyDuration { get; set; } = ModConfiguration.EnablePregnancyDurationDefault;

    [SettingPropertyInteger(Texts.Ids.AdjustPregnancyDuration, ModConfiguration.AdjustPregnancyDurationMin, ModConfiguration.AdjustPregnancyDurationMax, WholeNumberFormat, Order = 1, RequireRestart = false, HintText = Texts.Ids.AdjustPregnancyDurationHint)]
    [SettingPropertyGroup(Texts.Ids.GroupPregnancyDuration, GroupOrder = 2)]
    public int AdjustPregnancyDuration { get; set; } = ModConfiguration.AdjustPregnancyDurationDefault;

    // "Technical settings" is always the last group and "Logging for debugging" its last entry.
    [SettingPropertyBool(Texts.Ids.LoggingEnabled, Order = 0, RequireRestart = false, HintText = Texts.Ids.LoggingEnabledHint)]
    [SettingPropertyGroup(Texts.Ids.GroupTechnical, GroupOrder = 3)]
    public bool LoggingEnabled { get; set; } = ModConfiguration.LoggingEnabledDefault;
}
