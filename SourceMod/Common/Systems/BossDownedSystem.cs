

using System.IO;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace SourceMod.Common.Systems
{
    public class BossDownedSystem : ModSystem
    {
        public static bool downedSourceBoss = false;

        public override void ClearWorld()
        {
            downedSourceBoss = false;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            tag["downedSourceBoss"] = downedSourceBoss;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            downedSourceBoss = tag.GetBool("downedSourceBoss");
        }
        public override void NetSend(BinaryWriter writer)
        {
            var flags = new BitsByte();
            flags[0] = downedSourceBoss;
            writer.Write(flags);
        }
        public override void NetReceive(BinaryReader reader)
        {
            BitsByte flags = reader.ReadByte();
            downedSourceBoss = flags[0];
        }
    }
}
