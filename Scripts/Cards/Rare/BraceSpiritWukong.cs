using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using WukongMod.CardPools;
using WukongMod.Cards.Base;
using WukongMod.Powers;

namespace WukongMod.Cards;

[Pool(typeof(WukongCardPool))]
public class BraceSpiritWukong() : BaseCardModel(
    canonicalEnergyCost: 2,
    type: CardType.Power,
    rarity: CardRarity.Rare,
    targetType: TargetType.Self)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BraceSpiritPower>(base.Owner.Creature, 1m, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.SetCustomBaseCost(1);
    }
}
