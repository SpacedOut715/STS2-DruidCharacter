using BaseLib.Abstracts;
using Druid.DruidCode.Extensions;
using Godot;

namespace Druid.DruidCode.Character
{
    public class DruidPotionPool : CustomPotionPoolModel
    {
        public override Color LabOutlineColor => Druid.Color;


        public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
        public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
    }
}