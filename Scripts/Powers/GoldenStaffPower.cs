using MegaCrit.Sts2.Core.Entities.Powers;

namespace WukongMod.Powers;

public class GoldenStaffPower : WukongBasePowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}
