using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace WukongMod.Cards.Base;

public abstract class BaseCardModel(
    int canonicalEnergyCost,
    CardType type,
    CardRarity rarity,
    TargetType targetType,
    bool shouldShowInCardLibrary = true,
    bool autoAdd = true)
    : CustomCardModel(canonicalEnergyCost, type, rarity, targetType, shouldShowInCardLibrary, autoAdd)
{
    public override string PortraitPath =>
        $"res://WukongMod/images/card_portraits/{RarityImageSubfolder(Rarity)}/{GetType().Name}.png";

    public override string CustomPortraitPath =>
        $"res://WukongMod/images/card_portraits/{RarityImageSubfolder(Rarity)}/big/{GetType().Name}.png";

    public override string BetaPortraitPath => PortraitPath;

    private static string RarityImageSubfolder(CardRarity r) =>
        r switch
        {
            CardRarity.Basic => "Basic",
            CardRarity.Common => "Common",
            CardRarity.Uncommon => "Uncommon",
            CardRarity.Rare => "Rare",
            _ => "Common"
        };
}
