using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;
using WukongMod.Cards;
using WukongMod.Characters;

namespace WukongMod.CardPools;

public class WukongCardPool : CustomCardPoolModel
{
    private const string EnergyIconPng =
        "res://WukongMod/images/atlases/ui_atlas.sprites/card/energy_Wukong.png";

    /// <summary>卡牌费用旁大号能量球贴图（可用 .png / .tres）。</summary>
    public override string? BigEnergyIconPath => EnergyIconPng;

    /// <summary>费用文本里小能量图标（与原版「X 能量」排版一致时常用同一张或单独小图）。</summary>
    public override string? TextEnergyIconPath => EnergyIconPng;

    public override string Title => "wukong";
    public override bool IsColorless => false;
    public override Color DeckEntryCardColor => WukongCharacter.DefaultColor;
    public override Color EnergyOutlineColor => WukongCharacter.OutlineColor;

    protected override CardModel[] GenerateAllCards() =>
    [
        ModelDb.Card<StrikeWukong>(),
        ModelDb.Card<DefendWukong>(),
        ModelDb.Card<SweepingStrikeWukong>(),
        ModelDb.Card<FireEyesWukong>(),
        ModelDb.Card<BraceSpiritWukong>(),
        ModelDb.Card<HeadSmashWukong>(),
        ModelDb.Card<InnateStrengthWukong>(),
        ModelDb.Card<PieceOfCakeWukong>(),
        ModelDb.Card<WildFlurryWukong>(),
        ModelDb.Card<StaffFlourishWukong>(),
        ModelDb.Card<PunishEvilPromoteGoodWukong>(),
        ModelDb.Card<ImpatientWukong>(),
        ModelDb.Card<MindLikeStillWaterWukong>(),
        ModelDb.Card<DrawEarthAsPrisonWukong>(),
        ModelDb.Card<UprootMountainsWukong>(),
        ModelDb.Card<TurnOfFortuneWukong>(),
        ModelDb.Card<OutOfNowhereWukong>(),
        ModelDb.Card<DoppelgangerWukong>(),
    ];

    public override float H => 0.12f;
    public override float S => 0.8f;
    public override float V => 0.83f;
}
