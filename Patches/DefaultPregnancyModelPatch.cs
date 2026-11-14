using ChildrenGrowFasterRedux.Core;
using HarmonyLib;
using TaleWorlds.CampaignSystem.GameComponents;

namespace ChildrenGrowFasterRedux.Patches;

// CGFR-FEATURE: Adjustable pregnancy duration | gate: setting:EnablePregnancyDuration | Postfix: replaces the vanilla day count with AdjustPregnancyDuration
[HarmonyPatch(typeof(DefaultPregnancyModel), nameof(DefaultPregnancyModel.PregnancyDurationInDays), MethodType.Getter)]
internal class DefaultPregnancyModelPatch
{
    private static void Postfix(ref float __result)
    {
        if (!ModSettings.EnablePregnancyDuration) return;
        __result = ModSettings.AdjustPregnancyDuration;
    }
}
