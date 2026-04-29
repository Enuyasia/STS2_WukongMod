using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;

namespace WukongMod.PotionPools;

public class WukongPotionPool : CustomPotionPoolModel
{
    protected override IEnumerable<PotionModel> GenerateAllPotions()
    {
        return new List<PotionModel>();
    }
}
