using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;
using WukongMod.Cards;

namespace WukongMod.CardPools;

public class WukongColorlessTokenPool : CustomCardPoolModel
{
    public override string Title => "wukong_colorless_token";
    public override string EnergyColorName => "colorless";
    public override string CardFrameMaterialPath => "card_frame_colorless";
    public override bool IsColorless => true;
    public override Color DeckEntryCardColor => new("A3A3A3FF");

    protected override CardModel[] GenerateAllCards() =>
    [
        ModelDb.Card<MonkeyBroodWukong>(),
    ];
}
