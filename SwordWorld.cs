using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria.UI;
using ThousandSwordsWorld.UI;
using ThousandSwordsWorld.Projectiles;
using Terraria.Localization;
using System;

namespace ThousandSwordsWorld.Items
{
    public class SwordWorld : ModItem
    {
        public List<int> storedSwords = new List<int>();
        public const int MaxSwords = 40;
        public override LocalizedText DisplayName => 
            Language.GetOrRegister("Mods.ThousandSwordsWorld.Projectiles.SwordWorld.DisplayName", 
                () => "Мир тысячи мечей");
        public override LocalizedText Tooltip =>
            Language.GetOrRegister("Mods.ThousandSwordsWorld.Projectiles.SwordWorld.ToolTip", 
                () => "Хранилище для мечей\nПКМ - открыть интерфейс\nЛКМ - создать меч-порталы");     
        public override void SetStaticDefaults()
        {
        }

        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.value = Item.sellPrice(0, 10, 0, 0);
            Item.rare = ItemRarityID.Cyan;
            Item.noMelee = true;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2) // ПКМ
            {
                SwordWorldUI.visible = !SwordWorldUI.visible;
                SwordWorldUI.storageItem = this;
                return false;
            }
            return true;
        }

        public override bool? UseItem(Player player)
        {
            if (storedSwords.Count == 0)
            {
                Main.NewText("Хранилище пусто!", Color.Orange);
                return false;
            }

            int portalCount = Math.Min(1 + storedSwords.Count / 10, 5);
            for (int i = 0; i < portalCount; i++)
            {
                Projectile.NewProjectile(
                    player.GetSource_ItemUse(Item),
                    player.Center + new Vector2(Main.rand.Next(-100, 100), -100),
                    Vector2.Zero,
                    ModContent.ProjectileType<SwordPortal>(),
                    0, 0, player.whoAmI);
            }
            return true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = Recipe.Create(Type);
            recipe.AddIngredient(ItemID.SwordStatue, 1);
            recipe.AddIngredient(ItemID.SoulofMight, 10);
            recipe.AddIngredient(ItemID.SoulofSight, 10);
            recipe.AddIngredient(ItemID.SoulofFright, 10);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            TooltipLine line = new TooltipLine(Mod, "SwordCount", $"Мечей в хранилище: {storedSwords.Count}/{MaxSwords}");
            tooltips.Add(line);
        }
    }
}