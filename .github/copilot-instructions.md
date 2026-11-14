ChildrenGrowFasterRedux: workspace instructions. They override the global file.

- <Prefix>: CGFR (Cgfr in type names). <Root> namespace and ModuleId: ChildrenGrowFasterRedux.
  The repo folder is ChildrenGrowFaster; the csproj (and so the ModuleId) is ChildrenGrowFasterRedux.
- Logger: `Diagnostics\CgfrLog.cs` (Debug / Warn / Error).
- Harmony: PatchAll runs in `SubModule.OnSubModuleLoad` with the assembly passed explicitly. One patch: `Patches\DefaultPregnancyModelPatch.cs`.
- `Core\ModInfo.cs` holds the ModuleId, file and folder names and the module root path.
- The mod saves nothing (SyncData is empty). `ChildrenGrowFasterCampaignBehavior` keeps its class name (data-store id).
- Kept exception: the MCM Id and FolderName stay "ChildrenGrowFasterRedux" (released).
- Kept exception: existing text ids have 8 random characters after CGFR_. Never rename them; new ids use 7.
