using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using WukongMod.Relics;

namespace WukongMod.Patch;

[HarmonyPatch(typeof(TouchOfOrobas), "RefinementUpgrades", MethodType.Getter)]
internal class TouchOfOrobasPatch
{
    [HarmonyPostfix]
    private static void Custom(ref Dictionary<ModelId, RelicModel> __result)
    {
        __result.Add(ModelDb.Relic<GoldenStaffShard>().Id, ModelDb.Relic<AwakenedGoldenStaff>());
    }
}
