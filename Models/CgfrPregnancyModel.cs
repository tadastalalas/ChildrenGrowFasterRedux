using ChildrenGrowFasterRedux.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace ChildrenGrowFasterRedux.Models;

// CGFR-FEATURE: Adjustable pregnancy duration | gate: setting:EnablePregnancyDuration | Wrapper: wraps the active PregnancyModel so other mods' pregnancy models stay in the chain
internal class CgfrPregnancyModel : PregnancyModel
{
    public override float PregnancyDurationInDays => ModSettings.EnablePregnancyDuration ? ModSettings.AdjustPregnancyDuration : BaseModel.PregnancyDurationInDays;

    public override float MaternalMortalityProbabilityInLabor => BaseModel.MaternalMortalityProbabilityInLabor;

    public override float StillbirthProbability => BaseModel.StillbirthProbability;

    public override float DeliveringFemaleOffspringProbability => BaseModel.DeliveringFemaleOffspringProbability;

    public override float DeliveringTwinsProbability => BaseModel.DeliveringTwinsProbability;

    public override float GetDailyChanceOfPregnancyForHero(Hero hero) => BaseModel.GetDailyChanceOfPregnancyForHero(hero);
}
