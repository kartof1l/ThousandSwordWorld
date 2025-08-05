using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.Localization;
using Terraria.ID;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using System;

namespace ThousandSwordsWorld.Projectiles
{
    public class HomingSword : ModProjectile
    {
        private const int HomingDelay = 40;
        private int homingTimer = 0;
        private NPC target = null;
        private Texture2D itemTexture;
        private Rectangle itemFrame;

        public override LocalizedText DisplayName => 
            Language.GetOrRegister("Mods.ThousandSwordsWorld.Projectiles.HomingSword.DisplayName", 
                () => "Самонаводящийся меч");

        public override void SetStaticDefaults()
        {
            // Опционально: можно добавить отображение в Bestiary
        }

        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 180;
            Projectile.DamageType = DamageClass.Melee;
        }

        public override void OnSpawn(IEntitySource source)
        {
            // Получаем тип меча из ai[0]
            if (Projectile.ai[0] > 0)
            {
                int itemType = (int)Projectile.ai[0];
                itemTexture = Terraria.GameContent.TextureAssets.Item[itemType].Value;
                itemFrame = Main.itemAnimations[itemType]?.GetFrame(itemTexture) ?? itemTexture.Frame();
            }
            else
            {
                // Дефолтная текстура, если тип не указан
                itemTexture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
                itemFrame = itemTexture.Frame();
            }
        }

        public override void AI()
        {
            homingTimer++;
            
            if (homingTimer >= HomingDelay)
            {
                FindTarget();
                
                if (target != null && target.active)
                {
                    Vector2 direction = target.Center - Projectile.Center;
                    direction.Normalize();
                    Projectile.velocity = direction * 15f;
                    Projectile.rotation = direction.ToRotation() + MathHelper.PiOver4;
                }
            }
            else
            {
                Projectile.velocity *= 0.98f;
                Projectile.rotation += 0.1f;
            }
        }

        private void FindTarget()
        {
            float maxDistance = 1000f;
            
            foreach (NPC npc in Main.npc)
            {
                if (npc.active && !npc.friendly && npc.life > 0 && !npc.dontTakeDamage)
                {
                    float distance = Vector2.Distance(Projectile.Center, npc.Center);
                    if (distance < maxDistance)
                    {
                        maxDistance = distance;
                        target = npc;
                    }
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            if (itemTexture == null) return true;

            float scale = Projectile.scale;
            if (itemFrame.Width > 32 || itemFrame.Height > 32)
            {
                scale = Math.Min(32f / itemFrame.Width, 32f / itemFrame.Height) * Projectile.scale;
            }

            Main.spriteBatch.Draw(
                itemTexture,
                Projectile.Center - Main.screenPosition,
                itemFrame,
                lightColor,
                Projectile.rotation,
                itemFrame.Size() / 2f,
                scale,
                SpriteEffects.None,
                0f
            );

            return false;
        }

        public override void Kill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, 
                    DustID.MagicMirror, 0f, 0f, 100, default, 1.5f);
            }
        }
    }
}