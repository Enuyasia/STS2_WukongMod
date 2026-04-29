using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;

namespace WukongMod.Patch;

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardPlayed))]
internal class GoldenStaffCardPlayedPatch
{
    [HarmonyPostfix]
    private static void Postfix(CombatState combatState, CardPlay cardPlay)
    {
        if (GoldenStaffState.PlayerCreature == null)
            return;

        if (cardPlay.Card?.Type != CardType.Attack)
            return;

        GoldenStaffState.AttacksThisTurn++;
    }
}
