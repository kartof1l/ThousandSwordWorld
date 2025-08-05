using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.UI;
using ThousandSwordsWorld.UI;

namespace ThousandSwordsWorld
{
    public class SwordWorldUISystem : ModSystem
    {
        private UserInterface swordWorldInterface;
        private SwordWorldUI swordWorldUI;

        public override void Load()
        {
            swordWorldUI = new SwordWorldUI();
            swordWorldInterface = new UserInterface();
            swordWorldInterface.SetState(swordWorldUI);
        }

        public override void UpdateUI(GameTime gameTime)
        {
            if (SwordWorldUI.visible)
            {
                swordWorldInterface?.Update(gameTime);
                PlayerInput.LockVanillaMouseScroll("ThousandSwordsWorld/SwordWorldUI");
            }
        }

        public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
        {
            int inventoryIndex = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Inventory"));
            if (inventoryIndex != -1)
            {
                layers.Insert(inventoryIndex, new LegacyGameInterfaceLayer(
                    "ThousandSwordsWorld: Sword World UI",
                    delegate {
                        if (SwordWorldUI.visible)
                        {
                            swordWorldInterface.Draw(Main.spriteBatch, new GameTime());
                        }
                        return true;
                    },
                    InterfaceScaleType.UI)
                );
            }
        }
    }
}