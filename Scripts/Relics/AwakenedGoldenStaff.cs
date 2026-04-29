using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;
using WukongMod.RelicPools;

namespace WukongMod.Relics;

[Pool(typeof(WukongRelicPool))]
public class AwakenedGoldenStaff : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override string BigIconPath => $"res://WukongMod/images/relics/big/{GetType().Name}.png";
    public override string PackedIconPath => $"res://WukongMod/images/relics/{GetType().Name}.png";
    protected override string PackedIconOutlinePath => PackedIconPath;
}
