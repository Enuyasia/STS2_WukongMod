using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using WukongMod.CardPools;
using WukongMod.Cards.Base;

namespace WukongMod.Cards;

[Pool(typeof(WukongCardPool))]
public class DoppelgangerWukong() : BaseCardModel(
    canonicalEnergyCost: 1,
    type: CardType.Skill,
    rarity: CardRarity.Rare,
    targetType: TargetType.Self)
{
    public override int MaxUpgradeLevel => 0;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatManager.Instance.IsOverOrEnding)
            return;
        ArgumentNullException.ThrowIfNull(base.CombatState);

        var clones = new List<CardModel>(10);
        for (int i = 0; i < 10; i++)
        {
            clones.Add(base.CombatState.CreateCard<MonkeyBroodWukong>(base.Owner));
        }
        await CardPileCmd.AddGeneratedCardsToCombat(clones, PileType.Hand, addedByPlayer: true);
    }
}
