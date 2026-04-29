using BaseLib.Abstracts;

namespace WukongMod.Powers;

public abstract class WukongBasePowerModel : CustomPowerModel
{
    public override string CustomPackedIconPath => $"res://WukongMod/images/powers/{GetType().Name}.png";

    public override string? CustomBigIconPath => $"res://WukongMod/images/powers/big/{GetType().Name}.png";
}
