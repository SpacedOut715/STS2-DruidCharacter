using BaseLib.Abstracts;
using BaseLib.Extensions;
using Druid.DruidCode.Extensions;
using Godot;

namespace Druid.DruidCode.Powers
{
    public abstract class DruidPower : CustomPowerModel
    {
        //Loads from Druid/images/powers/your_power.png
        public override string CustomPackedIconPath
        {
            get
            {
                var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
                return ResourceLoader.Exists(path) ? path : "power.png".PowerImagePath();
            }
        }

        public override string CustomBigIconPath
        {
            get
            {
                var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
                return ResourceLoader.Exists(path) ? path : "power.png".BigPowerImagePath();
            }
        }
    }
}