using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using WukongMod.CardPools;
using WukongMod.Cards.Base;

namespace WukongMod.Cards;

[Pool(typeof(WukongCardPool))]
public class ImpatientWukong() : BaseCardModel(
    canonicalEnergyCost: 1,
    type: CardType.Skill,
    rarity: CardRarity.Common,
    targetType: TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new CardsVar(1), new PowerVar<VigorPower>(3)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.BaseValue, base.Owner);
        await PowerCmd.Apply<VigorPower>(
            base.Owner.Creature,
            base.DynamicVars[nameof(VigorPower)].BaseValue,
            base.Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
