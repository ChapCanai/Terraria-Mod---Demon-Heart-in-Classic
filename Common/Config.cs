using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace DemonHeartInClassic.Common
{
    public class Config : ModConfig
    {
        public static Config Instance;
        public override void OnLoaded() { Instance = this; }

        public override ConfigScope Mode => ConfigScope.ServerSide;

        [DefaultValue(true)]
        public bool WallOfFleshDrop;
    }
}