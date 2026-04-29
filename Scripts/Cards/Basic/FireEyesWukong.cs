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
public class FireEyesWukong() : BaseCardModel(
    canonicalEnergyCost: 0,
    type: CardType.Skill,
    rarity: CardRarity.Basic,
    targetType: TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Vulnerable", 1m)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(base.CombatState, "CombatState");
        await PowerCmd.Apply<VulnerablePower>(
            base.CombatState.HittableEnemies,
            base.DynamicVars["Vulnerable"].BaseValue,
            base.Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Vulnerable"].UpgradeValueBy(1m);
    }
}
