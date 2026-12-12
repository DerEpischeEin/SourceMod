using System;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using Terraria.Audio;

namespace SourceMod.Content.Projectiles 
{     
    public class sourceSlash : ModProjectile
    {
        public static readonly SoundStyle errSlash = new("SourceMod/Content/Sounds/errSound") { PitchVariance = 0.3f };

        public override void AI()
        {
            Projectile.ai[0]++;
            Projectile.rotation = Projectile.velocity.ToRotation();
            if (Projectile.ai[0] == 60f)
            {
                Projectile.Kill();
            }
        }
        public override bool OnTileCollide(Vector2 oldVelocity)
        {
            bool kill = false;
            int tiles = 0;
            tiles++;
            if (tiles >= 10)
            {
                kill = true;
            }
            return kill;
        }

        public override void SetDefaults()
        {
            Projectile.width = 18;
            Projectile.height = 64;
            Projectile.aiStyle = -1;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 600;
            Projectile.penetrate = -1;
        } 
        
        public override void OnKill(int timeLeft)
        {
            Collision.HitTiles(Projectile.position, Projectile.velocity, Projectile.width, Projectile.height);
            SoundEngine.PlaySound(errSlash, Projectile.position);
        }
    }
}