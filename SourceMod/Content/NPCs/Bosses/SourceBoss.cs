using SourceMod.Common.Systems;
using SourceMod.Content.Items;
using SourceMod.Content.Items.Consumables;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace SourceMod.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class SourceBoss : ModNPC
    {
        public override void SetStaticDefaults()
        {
            Main.npcFrameCount[Type] = 8;

            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);

            NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;

            NPCID.Sets.NPCBestiaryDrawModifiers drawMods = new()
            {
                PortraitScale = 0.6f,
                PortraitPositionYOverride = 0f
            };

            NPCID.Sets.NPCBestiaryDrawOffset.Add(Type, drawMods);
        }

        public override void SetDefaults()
        {
            NPC.width = 64;
            NPC.height = 128;

            NPC.damage = 32;
            NPC.defense = 15;

            NPC.lifeMax = 10000;

            NPC.knockBackResist = 0f;

            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;

            NPC.noGravity = true;
            NPC.noTileCollide = true;

            NPC.SpawnWithHigherTime(30);
            NPC.boss = true;
            NPC.npcSlots = 10f;


            NPC.aiStyle = NPCAIStyleID.DemonEye;
            


        }
        public override bool CanHitPlayer(Player target, ref int cooldownSlot)
        {
            cooldownSlot = ImmunityCooldownID.Bosses;
            return true;
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot)
        {
            npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<SourceBar>(), 1 , 2, 5));
            npcLoot.Add(ItemDropRule.BossBag(ModContent.ItemType<SourceBossBag>()));
        }
        public override void OnKill()
        {
            NPC.SetEventFlagCleared(ref BossDownedSystem.downedSourceBoss, -1); 
        }
    }
}
