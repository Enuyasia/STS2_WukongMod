using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using WukongMod.CardPools;
using WukongMod.Cards.Base;

namespace WukongMod.Cards;

/// <summary>出其不意：自身易伤；随机自动打出手牌（次数=Repeat，升级 +1）；再随机消耗 1 张手牌。</summary>
[Pool(typeof(WukongCardPool))]
public class OutOfNowhereWukong() : BaseCardModel(
    canonicalEnergyCost: 1,
    type: CardType.Skill,
    rarity: CardRarity.Uncommon,
    targetType: TargetType.Self)
{
    private const string ExhaustHandKey = "ExhaustHand";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<VulnerablePower>(1m),
        new RepeatVar(1),
        new CardsVar(ExhaustHandKey, 1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<VulnerablePower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<VulnerablePower>(
            base.Owner.Creature,
            base.DynamicVars.Vulnerable.BaseValue,
            base.Owner.Creature,
            this);
        for (int i = 0; i < base.DynamicVars.Repeat.IntValue; i++)
        {
            if (CombatManager.Instance.IsOverOrEnding)
                break;
            await TryAutoPlayOneRandomFromHand(choiceContext);
        }
        if (CombatManager.Instance.IsOverOrEnding)
            return;
        List<CardModel> hand = PileType.Hand.GetPile(base.Owner).Cards.ToList();
        int exhaustCount = System.Math.Min(base.DynamicVars[ExhaustHandKey].IntValue, hand.Count);
        foreach (CardModel card in hand.StableShuffle(base.Owner.RunState.Rng.Shuffle).Take(exhaustCount))
        {
            if (CombatManager.Instance.IsOverOrEnding)
                break;
            await CardCmd.Exhaust(choiceContext, card);
        }
    }

    private async Task TryAutoPlayOneRandomFromHand(PlayerChoiceContext choiceContext)
    {
        List<CardModel> playable = PileType.Hand.GetPile(base.Owner).Cards
            .Where(c => !c.Keywords.Contains(CardKeyword.Unplayable))
            .ToList();
        if (playable.Count == 0)
            return;
        CardModel? cardModel = base.Owner.RunState.Rng.CombatCardSelection.NextItem(playable);
        if (cardModel is null)
            return;
        await CardCmd.AutoPlay(choiceContext, cardModel, null);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Repeat.UpgradeValueBy(1m);
    }
}
