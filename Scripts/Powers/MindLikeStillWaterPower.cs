using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using WukongMod.Patch;

namespace WukongMod.Powers;

public class MindLikeStillWaterPower : WukongBasePowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, CombatState combatState)
    {
        if (player != base.Owner.Player)
            return;

        if (GoldenStaffState.AttacksLastCompletedPlayerTurn != 0)
            return;

        await CardPileCmd.ShuffleIfNecessary(choiceContext, base.Owner.Player);
        var drawCards = PileType.Draw.GetPile(base.Owner.Player).Cards;
        if (drawCards.Count == 0)
            return;

        await CardPileCmd.Add(
            await CardSelectCmd.FromSimpleGrid(
                choiceContext,
                (from c in drawCards
                    orderby c.Rarity, c.Id
                    select c).ToList(),
                base.Owner.Player,
                new CardSelectorPrefs(base.SelectionScreenPrompt, 1)),
            PileType.Hand);
    }
}
