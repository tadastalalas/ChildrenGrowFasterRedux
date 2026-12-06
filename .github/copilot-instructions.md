ChildrenGrowFasterRedux: workspace instructions. They override the global file.

- <Prefix>: CGFR (Cgfr in type names). <Root> namespace and ModuleId: ChildrenGrowFasterRedux.
  The repo folder is ChildrenGrowFaster; the csproj (and so the ModuleId) is ChildrenGrowFasterRedux.
- Logger: `Diagnostics\CgfrLog.cs` (Debug / Warn / Error).
- Harmony: the mod has no Harmony patches and no PatchAll. Harmony stays a required dependency because the module loader DLL references it.
- Game models: one wrapper, `Models\CgfrPregnancyModel.cs` (registered with AddModel in `SubModule.OnGameStart`).
- `Core\ModInfo.cs` holds the ModuleId, file and folder names and the module root path.
- The mod saves nothing (SyncData is empty). `ChildrenGrowFasterCampaignBehavior` keeps its class name (data-store id).
- Kept exception: the MCM Id and FolderName stay "ChildrenGrowFasterRedux" (released).
- Kept exception: existing text ids have 8 random characters after CGFR_. Never rename them; new ids use 7.
