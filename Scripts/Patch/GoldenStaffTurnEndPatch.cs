using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models.Powers;

namespace WukongMod.Patch;

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterTurnEnd))]
internal class GoldenStaffTurnEndPatch
{
    [HarmonyPostfix]
    private static void Postfix(CombatState combatState, CombatSide side, ref Task __result)
    {
        __result = ApplyStrengthAfterOriginal(__result, side);
    }

    private static async Task ApplyStrengthAfterOriginal(Task originalTask, CombatSide side)
    {
        await originalTask;

        var creature = GoldenStaffState.PlayerCreature;
        if (creature == null || side != creature.Side)
            return;

        int toRemove = GoldenStaffState.StrengthToRemove;
        if (toRemove > 0)
            await PowerCmd.Apply<StrengthPower>(creature, -toRemove, creature, null);

        int count = GoldenStaffState.AttacksThisTurn;
        GoldenStaffState.AttacksLastCompletedPlayerTurn = count;
        GoldenStaffState.AttacksThisTurn = 0;
        GoldenStaffState.StrengthToRemove = count;

        if (count > 0)
            await PowerCmd.Apply<StrengthPower>(creature, count, creature, null);
    }
}
