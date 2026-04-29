using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using WukongMod.CardPools;
using WukongMod.Cards.Base;

namespace WukongMod.Cards;

[Pool(typeof(WukongCardPool))]
public class UprootMountainsWukong() : BaseCardModel(
    canonicalEnergyCost: 2,
    type: CardType.Skill,
    rarity: CardRarity.Rare,
    targetType: TargetType.Self)
{
    public override HashSet<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(3)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<GiantRock>(base.IsUpgraded)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        IEnumerable<CardModel> drawn = await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.BaseValue, base.Owner);
        var combat = CombatState;
        ArgumentNullException.ThrowIfNull(combat);
        foreach (CardModel card in drawn)
        {
            if (card is not { IsTransformable: true })
                continue;
            CardModel rock = combat.CreateCard<GiantRock>(base.Owner);
            if (IsUpgraded)
                CardCmd.Upgrade(rock);
            await CardCmd.Transform(card, rock);
        }
    }
}
