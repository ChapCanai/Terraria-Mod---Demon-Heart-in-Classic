using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DemonHeartInClassic.Common
{
    public class DemonHeartDropGlobalNPC : GlobalNPC
    {
        public override void OnKill(NPC npc)
        {
            if (npc.type != NPCID.WallofFlesh) return;
            if (Main.netMode == NetmodeID.MultiplayerClient) return;
            if (Main.expertMode || Main.masterMode) return;

            var config = Config.Instance;
            if (config == null) return;
            if (!config.WallOfFleshDrop) return;

            npc.DropItemInstanced(npc.position, npc.Size, ItemID.DemonHeart, 1, true);
        }
    }
}