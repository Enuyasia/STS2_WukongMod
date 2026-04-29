using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using WukongMod.CardPools;
using WukongMod.Cards;
using WukongMod.PotionPools;
using WukongMod.RelicPools;
using WukongMod.Relics;

namespace WukongMod.Characters;

public sealed class WukongCharacter : CustomCharacterModel
{
    public static readonly Color DefaultColor = new("D4A030");
    public static readonly Color OutlineColor = new("E8C252");

    public override CharacterGender Gender => CharacterGender.Masculine;

    protected override CharacterModel? UnlocksAfterRunAs => null;

    public override Color NameColor => new("#D4A030");

    public override int StartingHp => 75;

    public override int StartingGold => 99;

    public override CardPoolModel CardPool => ModelDb.CardPool<WukongCardPool>();

    public override PotionPoolModel PotionPool => ModelDb.PotionPool<WukongPotionPool>();

    public override RelicPoolModel RelicPool => ModelDb.RelicPool<WukongRelicPool>();

    public override List<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<GoldenStaffShard>()
    ];

    public override List<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeWukong>(),
        ModelDb.Card<StrikeWukong>(),
        ModelDb.Card<StrikeWukong>(),
        ModelDb.Card<StrikeWukong>(),
        ModelDb.Card<DefendWukong>(),
        ModelDb.Card<DefendWukong>(),
        ModelDb.Card<DefendWukong>(),
        ModelDb.Card<DefendWukong>(),
        ModelDb.Card<FireEyesWukong>()
    ];

    public override float AttackAnimDelay => 0.15f;

    public override float CastAnimDelay => 0.25f;

    public override Color EnergyLabelOutlineColor => OutlineColor;

    public override Color DialogueColor => DefaultColor;

    public override Color MapDrawingColor => DefaultColor;

    public override Color RemoteTargetingLineColor => DefaultColor;

    public override Color RemoteTargetingLineOutline => OutlineColor;

    public override string CharacterSelectSfx =>
        ModelDb.Character<Ironclad>().CharacterSelectSfx;

    public override string CharacterTransitionSfx => "event:/sfx/ui/wipe_ironclad";

    public override string? CustomVisualPath => $"res://{MainFile.ModId}/scenes/creature_visuals/wukong.tscn";

    public override string? CustomTrailPath =>
        SceneHelper.GetScenePath("vfx/card_trail_ironclad");

    public override string? CustomIconPath =>
        $"res://{MainFile.ModId}/scenes/ui/character_icons/wukong_icon.tscn";

    public override string? CustomIconTexturePath =>
        $"res://{MainFile.ModId}/images/ui/top_panel/character_icon_wukong.png";

    public override string? CustomEnergyCounterPath =>
        SceneHelper.GetScenePath("combat/energy_counters/ironclad_energy_counter");

    public override string? CustomRestSiteAnimPath =>
        SceneHelper.GetScenePath("rest_site/characters/ironclad_rest_site");

    public override string? CustomMerchantAnimPath =>
        SceneHelper.GetScenePath("merchant/characters/ironclad_merchant");

    public override string? CustomArmPointingTexturePath =>
        ImageHelper.GetImagePath("ui/hands/multiplayer_hand_ironclad_point.png");

    public override string? CustomArmRockTexturePath =>
        ImageHelper.GetImagePath("ui/hands/multiplayer_hand_ironclad_rock.png");

    public override string? CustomArmPaperTexturePath =>
        ImageHelper.GetImagePath("ui/hands/multiplayer_hand_ironclad_paper.png");

    public override string? CustomArmScissorsTexturePath =>
        ImageHelper.GetImagePath("ui/hands/multiplayer_hand_ironclad_scissors.png");

    public override string? CustomCharacterSelectBg =>
        $"res://{MainFile.ModId}/scenes/screens/char_select/char_select_bg_wukong.tscn";

    public override string? CustomCharacterSelectIconPath =>
        $"res://{MainFile.ModId}/images/charui/char_select_wukong.png";

    public override string CustomCharacterSelectLockedIconPath =>
        $"res://{MainFile.ModId}/images/charui/char_select_wukong_locked.png";

    public override string? CustomCharacterSelectTransitionPath =>
        "res://materials/transitions/ironclad_transition_mat.tres";

    public override string CustomMapMarkerPath =>
        $"res://{MainFile.ModId}/images/map/map_marker_wukong.png";

    public override List<string> GetArchitectAttackVfx() => [];
}
