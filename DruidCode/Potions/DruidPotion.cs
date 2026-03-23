using BaseLib.Abstracts;
using BaseLib.Utils;
using Druid.DruidCode.Character;

namespace Druid.DruidCode.Potions
{
    [Pool(typeof(DruidPotionPool))]
    public abstract class DruidPotion : CustomPotionModel;
}