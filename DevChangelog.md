## CGFR v1.5.7.1

- `Models\CgfrPregnancyModel.cs` wraps the active `PregnancyModel` (was Harmony Postfix on the `DefaultPregnancyModel.PregnancyDurationInDays` getter, `Patches\DefaultPregnancyModelPatch.cs`, deleted).
  - `PregnancyDurationInDays`: `ModSettings.AdjustPregnancyDuration` when `ModSettings.EnablePregnancyDuration` is on, else `BaseModel.PregnancyDurationInDays`. Every other member forwards to `BaseModel`.
  - Registered with `campaignGameStarter.AddModel(new CgfrPregnancyModel())` in `SubModule.OnGameStart` (campaign game mode only, before `AddBehavior`).
  - Why: the patch silently stopped working when another mod replaced the pregnancy model; the wrapper keeps the earlier model in the chain and is compiler-checked.
  - Same abstract members in 1.4.7, 1.4.8 and 1.5.7: no `#if`. Vanilla reads the value only through `Campaign.Current.Models.PregnancyModel` (`PregnancyCampaignBehavior`, `PregnancyLogEntry`, `ChildbirthLogEntry`); no `is DefaultPregnancyModel` checks.
- `SubModule.OnSubModuleLoad` (Harmony `PatchAll`) removed: the mod has no Harmony patches left.
  - Harmony stays required in `SubModule.xml` and `Lib.Harmony` stays in the csproj: the generated `Bannerlord.ModuleLoader.ChildrenGrowFasterRedux.dll` references `0Harmony`.
- Texts changed (ids kept, all 13 language files): `CGFR_vF2aVt8N` "Pregnancy Duration (Harmony Patch)" → "Pregnancy Duration"; `CGFR_WcwRhJm0` hint no longer mentions the Harmony patch and now gives load-order advice.
- Version 1.5.7.0 → 1.5.7.1 (`ChildrenGrowFasterRedux.csproj`).
- Save compatibility: none (models are not saved).
- Test: pregnancy duration setting on/off with and without another pregnancy-model mod (e.g. Dramalord) above this mod.