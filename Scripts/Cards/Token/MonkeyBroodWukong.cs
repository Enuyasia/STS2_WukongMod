using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using WukongMod.CardPools;
using WukongMod.Cards.Base;

namespace WukongMod.Cards;

[Pool(typeof(WukongColorlessTokenPool))]
public class MonkeyBroodWukong() : BaseCardModel(
    canonicalEnergyCost: 0,
    type: CardType.Attack,
    rarity: CardRarity.Token,
    targetType: TargetType.AnyEnemy,
    shouldShowInCardLibrary: false)
{
    public override CardPoolModel Pool => ModelDb.CardPool<WukongColorlessTokenPool>();

    public override int MaxUpgradeLevel => 0;

    public override bool GainsBlock => true;

    public override HashSet<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(5m, ValueProp.Move),
        new BlockVar(3m, ValueProp.Move)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .Execute(choiceContext);
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
    }
}
