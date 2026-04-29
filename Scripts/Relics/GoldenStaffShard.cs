using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using WukongMod.RelicPools;

namespace WukongMod.Relics;

[Pool(typeof(WukongRelicPool))]
public class GoldenStaffShard : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override string BigIconPath => $"res://WukongMod/images/relics/big/{GetType().Name}.png";
    public override string PackedIconPath => $"res://WukongMod/images/relics/{GetType().Name}.png";
    protected override string PackedIconOutlinePath => PackedIconPath;

    public override RelicModel? GetUpgradeReplacement() => ModelDb.Relic<AwakenedGoldenStaff>();
}
