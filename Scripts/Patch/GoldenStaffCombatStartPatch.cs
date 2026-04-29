using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Runs;
using WukongMod.Characters;
using WukongMod.Powers;

namespace WukongMod.Patch;

internal static class GoldenStaffState
{
    public static Creature? PlayerCreature;
    public static int AttacksThisTurn;
    public static int AttacksLastCompletedPlayerTurn;
    public static int StrengthToRemove;

    public static void Reset()
    {
        PlayerCreature = null;
        AttacksThisTurn = 0;
        AttacksLastCompletedPlayerTurn = 0;
        StrengthToRemove = 0;
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCombatStart))]
internal class GoldenStaffCombatStartPatch
{
    [HarmonyPostfix]
    private static void Postfix(IRunState runState, CombatState? combatState, ref Task __result)
    {
        __result = ApplyAfterOriginal(__result, runState, combatState);
    }

    private static async Task ApplyAfterOriginal(Task originalTask, IRunState runState, CombatState? combatState)
    {
        await originalTask;
        GoldenStaffState.Reset();

        if (combatState == null)
            return;

        var localPlayer = LocalContext.GetMe(runState);
        if (localPlayer?.Character is not WukongCharacter)
            return;

        GoldenStaffState.PlayerCreature = localPlayer.Creature;
        await PowerCmd.Apply<GoldenStaffPower>(localPlayer.Creature, 1m, localPlayer.Creature, null);
    }
}
