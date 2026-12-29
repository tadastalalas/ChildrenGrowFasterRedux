using ChildrenGrowFasterRedux.Behaviors;
using ChildrenGrowFasterRedux.Core;
using ChildrenGrowFasterRedux.Models;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace ChildrenGrowFasterRedux;

public class SubModule : MBSubModuleBase
{
    protected override void OnSubModuleLoad()
    {
        base.OnSubModuleLoad();
        McmBridge.Load();
    }

    protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
    {
        base.OnGameStart(game, gameStarterObject);
        if (Campaign.Current is not Campaign { GameMode: CampaignGameMode.Campaign }) return;
        ModSettings.Reload();
        CampaignGameStarter campaignGameStarter = (CampaignGameStarter)gameStarterObject;
        campaignGameStarter.AddModel(new CgfrPregnancyModel());
        campaignGameStarter.AddBehavior(new ChildrenGrowFasterCampaignBehavior());
    }
}
