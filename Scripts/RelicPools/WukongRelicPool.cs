using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;
using WukongMod.Characters;
using WukongMod.Relics;

namespace WukongMod.RelicPools;

public class WukongRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => WukongCharacter.DefaultColor;

    protected override IEnumerable<RelicModel> GenerateAllRelics()
    {
        return
        [
            ModelDb.Relic<GoldenStaffShard>(),
        ];
    }
}
