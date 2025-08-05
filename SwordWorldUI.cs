using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.DataStructures;
using ThousandSwordsWorld.Items;
using Terraria.Localization;
using ThousandSwordsWorld;

namespace ThousandSwordsWorld.UI
{
    public class SwordWorldUI : UIState
    {
        public static bool visible = false;
        public static SwordWorld storageItem;
        private UIPanel panel;
        private List<NewUIItemSlot> slots;
        private const int Columns = 10;
        private const int Rows = 10;
        private UITextPanel<string> closeButton;

        public static void Open(SwordWorld item)
        {
            storageItem = item;
            visible = true;
            SoundEngine.PlaySound(SoundID.MenuOpen);
        }

        public override void OnInitialize()
        {
            panel = new UIPanel();
            panel.Width.Set(500f, 0f);
            panel.Height.Set(500f, 0f); // Увеличил высоту для 10 рядов
            panel.HAlign = 0.5f;
            panel.VAlign = 0.5f;
            panel.BackgroundColor = new Color(33, 43, 79) * 0.8f;
            Append(panel);

            closeButton = new UITextPanel<string>("X", 0.8f, true)
            {
                Width = { Pixels = 25 },
                Height = { Pixels = 25 },
                Left = { Pixels = -30, Percent = 1f },
                Top = { Pixels = 10 }
            };
            closeButton.OnLeftClick += (evt, elm) => 
            {
                visible = false;
                SoundEngine.PlaySound(SoundID.MenuClose);
            };
            panel.Append(closeButton);

            slots = new List<NewUIItemSlot>();
            for (int i = 0; i < Columns * Rows; i++)
            {
                var slot = new NewUIItemSlot();
                slot.Left.Set(10 + (i % Columns) * 48, 0f);
                slot.Top.Set(40 + (i / Columns) * 48, 0f); // Сдвиг вниз для заголовка
                slot.Width.Set(44f, 0f);
                slot.Height.Set(44f, 0f);
                
                int index = i;
                slot.OnClick += (evt, elm) => OnSlotClick(index);
                
                panel.Append(slot);
                slots.Add(slot);
            }
        }

        private bool isProcessingClick = false;

        private void OnSlotClick(int index)
        {
            // Блокировка повторных кликов
            if (isProcessingClick || storageItem == null || Main.myPlayer != Main.LocalPlayer.whoAmI) 
                return;
            
            isProcessingClick = true;
            try
            {
                Player player = Main.LocalPlayer;
                Item mouseItem = Main.mouseItem;

                // Добавление предмета
                if (!mouseItem.IsAir && IsSwordValid(mouseItem))
                {
                    if (storageItem.storedSwords.Count < SwordWorld.MaxSwords)
                    {
                        // Проверка на дубликаты
                        if (storageItem.storedSwords.Contains(mouseItem.type))
                        {
                            Main.NewText("Этот предмет уже в хранилище!", Color.Orange);
                            return;
                        }

                        storageItem.storedSwords.Add(mouseItem.type);
                        
                        // Сетевой режим: только для владельца
                        if (Main.netMode == NetmodeID.SinglePlayer)
                        {
                            mouseItem.stack--;
                            if (mouseItem.stack <= 0) mouseItem.TurnToAir();
                        }
                        // Мультиплеер: синхронизировать
                        else
                        {
                            Item item = mouseItem.Clone();
                            item.stack = 1;
                            player.inventory[player.selectedItem].stack--;
                            
                            if (player.inventory[player.selectedItem].stack <= 0)
                                player.inventory[player.selectedItem].TurnToAir();
                            
                            // Синхронизация инвентаря
                            NetMessage.SendData(MessageID.SyncEquipment, -1, -1, null, player.whoAmI, player.selectedItem);
                        }
                        
                        SoundEngine.PlaySound(SoundID.Grab);
                        SyncStorage();
                        UpdateSlots();
                        return;
                    }
                    Main.NewText("Хранилище заполнено!", Color.Red);
                    return;
                }

                // Извлечение предмета
                if (index < storageItem.storedSwords.Count)
                {
                    int swordType = storageItem.storedSwords[index];
                    player.QuickSpawnItem(player.GetSource_FromThis(), swordType, 1);
                    storageItem.storedSwords.RemoveAt(index);
                    SoundEngine.PlaySound(SoundID.Grab);
                    SyncStorage();
                    UpdateSlots();
                }
            }
            finally
            {
                isProcessingClick = false;
            }
        }

        private void SyncStorage()
        {
            if (storageItem == null) return;

            // Синхронизация в мультиплеере
            if (Main.netMode == NetmodeID.MultiplayerClient)
            {
                var packet = ModContent.GetInstance<ThousandSwords>().GetPacket();
                packet.Write((byte)1); // Packet ID
                packet.Write(storageItem.Item.whoAmI);
                packet.Write(storageItem.storedSwords.Count);
                foreach (var type in storageItem.storedSwords)
                    packet.Write(type);
                packet.Send();
            }
            
            // Помечаем мир как измененный для сохранения
            if (Main.netMode != NetmodeID.Server)
                Main.LocalPlayer.chest = -1;
        }
        private bool IsSwordValid(Item item)
{
                // Проверка на отсутствие предмета и нулевой/отрицательный урон
            if (item.IsAir || item.damage <= 0) return false;

            // Проверяем, является ли предмет оружием (любого типа)
            // 1. Проверка по DamageType (любой тип урона, кроме мирного)
            if (item.DamageType != DamageClass.Default)
                return true;

            // 2. Дополнительные проверки для специфических случаев
            if (item.ModItem != null)
            {
                // Проверка для модовых предметов, которые могут быть оружием
                // но не имеют стандартного DamageType
                string fullName = item.ModItem.GetType().FullName ?? "";
                
                // Проверка по названиям классов (можно расширить список)
                if (fullName.Contains("Weapon") || 
                    fullName.Contains("Gun") ||
                    fullName.Contains("Bow") ||
                    fullName.Contains("Magic") ||
                    fullName.Contains("Ranged") ||
                    fullName.Contains("Throwable"))
                    return true;

                // Проверка по названию предмета
                string itemName = item.Name.ToLower();
                if (itemName.Contains("weapon") || 
                    itemName.Contains("gun") ||
                    itemName.Contains("bow") ||
                    itemName.Contains("оружие") ||
                    itemName.Contains("меч") ||
                    itemName.Contains("sword"))
                    return true;
            }

            // Если предмет не прошёл ни одну проверку
            return false;
        }
        private void UpdateSlots()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                slots[i].Item = i < storageItem.storedSwords.Count 
                    ? new Item(storageItem.storedSwords[i]) 
                    : new Item();
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            if (!visible || storageItem == null) return;
            UpdateSlots();
            base.Draw(spriteBatch);
        }

        public override void Update(GameTime gameTime)
        {
            if (storageItem == null || storageItem.Item == null || storageItem.Item.IsAir)
                visible = false;
        }
    }

    public class NewUIItemSlot : UIElement
    {
        public Item Item = new Item();
        public event MouseEvent OnClick;

        public override void LeftMouseDown(UIMouseEvent evt)
        {
            OnClick?.Invoke(evt, this);
            base.LeftMouseDown(evt);
        }
        
        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle dimensions = GetDimensions();
            Texture2D slotTexture = Terraria.GameContent.TextureAssets.InventoryBack.Value;
            
            spriteBatch.Draw(
                slotTexture,
                dimensions.Position(),
                null,
                Color.White * 0.8f,
                0f,
                Vector2.Zero,
                dimensions.Width / slotTexture.Width,
                SpriteEffects.None,
                0f
            );

            if (!Item.IsAir)
            {
                Texture2D itemTexture = Terraria.GameContent.TextureAssets.Item[Item.type].Value;
                Rectangle frame = Main.itemAnimations[Item.type]?.GetFrame(itemTexture) ?? itemTexture.Frame();
                
                float scale = 1f;
                if (frame.Width > 32 || frame.Height > 32)
                    scale = frame.Width > frame.Height ? 32f / frame.Width : 32f / frame.Height;
                
                spriteBatch.Draw(
                    itemTexture,
                    dimensions.Center(),
                    frame,
                    Item.GetAlpha(Color.White),
                    0f,
                    frame.Size() / 2f,
                    scale,
                    SpriteEffects.None,
                    0f
                );

                if (Item.stack > 1)
                {
                    Utils.DrawBorderStringFourWay(
                        spriteBatch,
                        Terraria.GameContent.FontAssets.ItemStack.Value,
                        Item.stack.ToString(),
                        dimensions.X + 10f,
                        dimensions.Y + 26f,
                        Color.White,
                        Color.Black,
                        new Vector2(0.3f)
                    );
                }
            }
        }
    }
}
