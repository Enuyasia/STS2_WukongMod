using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using WukongMod.CardPools;
using WukongMod.Cards.Base;

namespace WukongMod.Cards;

/// <summary>时来运转：本回合能量、抽牌，下回合再得 1 能量（下回合数值不随本牌升级改变）。</summary>
[Pool(typeof(WukongCardPool))]
public class TurnOfFortuneWukong() : BaseCardModel(
    canonicalEnergyCost: 0,
    type: CardType.Skill,
    rarity: CardRarity.Uncommon,
    targetType: TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [base.EnergyHoverTip, HoverTipFactory.FromPower<EnergyNextTurnPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new EnergyVar(1), new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PlayerCmd.GainEnergy(base.DynamicVars.Energy.IntValue, base.Owner);
        await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.BaseValue, base.Owner);
        await PowerCmd.Apply<EnergyNextTurnPower>(base.Owner.Creature, 1, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Energy.UpgradeValueBy(1m);
    }
}
