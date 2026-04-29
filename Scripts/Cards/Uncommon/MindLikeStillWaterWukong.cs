using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using WukongMod.CardPools;
using WukongMod.Cards.Base;
using WukongMod.Patch;
using WukongMod.Powers;

namespace WukongMod.Cards;

[Pool(typeof(WukongCardPool))]
public class MindLikeStillWaterWukong() : BaseCardModel(
    canonicalEnergyCost: 2,
    type: CardType.Power,
    rarity: CardRarity.Uncommon,
    targetType: TargetType.Self)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (GoldenStaffState.AttacksThisTurn == 0)
            await PowerCmd.Apply<MindLikeStillWaterPower>(base.Owner.Creature, 1m, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.SetCustomBaseCost(1);
    }
}
