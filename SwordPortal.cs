using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using System;
using Terraria.DataStructures;
using Terraria.Localization;
using ThousandSwordsWorld.Items;
using ThousandSwordsWorld.UI;

namespace ThousandSwordsWorld.Projectiles
{
    public class SwordPortal : ModProjectile
    {
        private int storedSwordType; // Добавлено поле для хранения типа меча

        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.timeLeft = 300;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
        }

        public override void AI()
        {
            if (Projectile.timeLeft % 30 == 0 && Main.rand.NextBool(3))
            {
                Player player = Main.player[Projectile.owner];
                var swordWorld = player.HeldItem.ModItem as SwordWorld;
                
                if (swordWorld?.storedSwords.Count > 0)
                {
                    int swordType = swordWorld.storedSwords[Main.rand.Next(swordWorld.storedSwords.Count)];
                    Projectile.NewProjectile(
                        Projectile.GetSource_FromThis(),
                        Projectile.Center,
                        new Vector2(0, -5),
                        ModContent.ProjectileType<HomingSword>(),
                        new Item(swordType).damage,
                        0, Projectile.owner, swordType);
                }
            }
        }

        public override void OnSpawn(IEntitySource source)
        {
            if (Projectile.ai[0] > 0)
            {
                storedSwordType = (int)Projectile.ai[0]; // Теперь storedSwordType доступен
            }
        }

        private void SpawnSword()
        {
            Player player = Main.player[Projectile.owner];
            
            // Получаем данные о мече
            Item sword = new Item();
            sword.SetDefaults(storedSwordType);

            // Создаем проекцию меча
            Vector2 spawnPosition = Projectile.Center + new Vector2(Main.rand.Next(-30, 30), Main.rand.Next(-30, 30));
            Vector2 velocity = new Vector2(0, -2f);
            
            int proj = Projectile.NewProjectile(
                Projectile.GetSource_FromThis(),
                spawnPosition,
                velocity,
                sword.shoot,
                sword.damage,
                sword.knockBack,
                player.whoAmI
            );

            // Настраиваем поведение через ModProjectile
            if (Main.projectile[proj].ModProjectile is HomingSword homingSword)
            {
                Main.projectile[proj].timeLeft = 180;
                Main.projectile[proj].penetrate = 1;
                Main.projectile[proj].originalDamage = sword.damage;
                
                // Дополнительные настройки HomingSword, если нужно
                // homingSword.SomeProperty = value;
            }
        }
    }
}