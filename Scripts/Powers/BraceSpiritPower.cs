using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace WukongMod.Powers;

public class BraceSpiritPower : WukongBasePowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task BeforeHandDraw(Player player, PlayerChoiceContext choiceContext, CombatState combatState)
    {
        if (player != base.Owner.Player)
            return;

        int drawCount = CountDistinctDebuffKinds(base.Owner);
        if (drawCount <= 0)
            return;

        Flash();
        await CardPileCmd.Draw(choiceContext, drawCount, player);
    }

    private static int CountDistinctDebuffKinds(Creature creature) =>
        creature.Powers
            .Where(p => p.Type == PowerType.Debuff && p.Amount > 0)
            .Select(p => p.Id)
            .Distinct()
            .Count();
}
