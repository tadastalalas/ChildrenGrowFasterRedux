# ChildrenGrowFasterRedux — Features

| Feature | Gate | File |
|---|---|---|
| Children grow faster or slower by a set rate (daily tick shifts birthdays) | setting:GrowthRate | `Behaviors\ChildrenGrowFasterCampaignBehavior.cs` |
| Children grow to adulthood instantly | setting:DoChildGrowToAdultInstantly | `Behaviors\ChildrenGrowFasterCampaignBehavior.cs` |
| Only the player's children / only the player clan's children are affected | setting:AffectOnlyPlayerChildren, setting:AffectOnlyPlayerClanChildren | `Behaviors\ChildrenGrowFasterCampaignBehavior.cs` |
| Adults age by the growth rate too (main hero can be excluded) | setting:AffectEveryone (+ ExcludeMainHeroFromAdultAging) | `Behaviors\ChildrenGrowFasterCampaignBehavior.cs` |
| Skipped "grows out of infancy" / "reaches teen age" events are fired by the mod | always (when the life-death cycle is on) | `Behaviors\ChildrenGrowFasterCampaignBehavior.cs` |
| Adjustable pregnancy duration (Wrapper: wraps the active PregnancyModel, PregnancyDurationInDays) | setting:EnablePregnancyDuration (+ AdjustPregnancyDuration) | `Models\CgfrPregnancyModel.cs`, `SubModule.cs` |
| Settings: MCM when loaded, otherwise ModConfiguration.xml | always | `Core\ModSettings.cs`, `Data\MCMSettings.cs`, `Data\ModConfiguration.cs`, `_Module\ModConfiguration.xml` |
| Log file (problems always, debug lines only when enabled) | setting:LoggingEnabled | `Diagnostics\CgfrLog.cs`, `Core\ModInfo.cs` |
| Localization (English + 12 languages) | — | `Core\Texts.cs`, `_Module\ModuleData\Languages\` |
