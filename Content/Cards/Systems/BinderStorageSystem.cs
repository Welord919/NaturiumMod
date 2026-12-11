using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.GameContent.UI.Elements;

namespace NaturiumMod.Content.Cards.Systems
{
    [Autoload(Side = ModSide.Client)]

    public class BinderStorageSystem : ModSystem
    {
        private UserInterface _userInterface;
        private BinderStorageUI _ui;

        private GameTime _lastUpdateUiGameTime = new GameTime();

        public static void Open(TheBinder binder)
        {
            if (Main.dedServ || binder == null)
                return;
            BinderStorageSystem system =
                ModContent.GetInstance<BinderStorageSystem>();
            if (system._ui == null || system._userInterface == null)
                return;
            // Using the same Binder again closes its open menu.
            if (system._userInterface.CurrentState == system._ui &&
                ReferenceEquals(system._ui.Binder, binder))
            {
                Close();
                return;
            }
            bool wasClosed =
                system._userInterface.CurrentState == null;
            system._ui.SetBinder(binder);
            system._userInterface.SetState(system._ui);
            if (wasClosed)
                SoundEngine.PlaySound(SoundID.MenuOpen);
        }

        public static void RefreshIfOpen(TheBinder binder)
        {
            if (Main.dedServ || binder == null)
                return;
            BinderStorageSystem system =
                ModContent.GetInstance<BinderStorageSystem>();
            if (system._ui != null &&
                system._ui.Binder == binder)
            {
                system._ui.RefreshRows();
            }
        }

        public static TheBinder GetOpenBinder(Player player)
        {
            if (Main.dedServ ||
                player == null ||
                !player.active ||
                player.whoAmI != Main.myPlayer)
            {
                return null;
            }
            BinderStorageSystem system =
                ModContent.GetInstance<BinderStorageSystem>();
            if (system._userInterface?.CurrentState != system._ui)
                return null;
            return system._ui?.Binder;
        }
        // Used by GlobalItem.CanRightClick for Shift-click depositing.

        public static bool CanShiftRightClickStore(Player player)
        {
            if (Main.dedServ ||
                player == null ||
                !player.active ||
                player.whoAmI != Main.myPlayer ||
                Main.gameMenu ||
                !Main.playerInventory)
            {
                return false;
            }
            bool shiftDown =
                Main.keyState.IsKeyDown(Keys.LeftShift) ||
                Main.keyState.IsKeyDown(Keys.RightShift);
            if (!shiftDown)
                return false;
            return GetOpenBinder(player) != null;
        }
        // Deposits the complete inventory stack through the same stacking
        // method used by normal Binder storage.

        public static bool TryShiftRightClickStore(
            Player player,
            Item item)
        {
            if (!CanShiftRightClickStore(player) ||
                item == null ||
                item.IsAir ||
                !TheBinder.IsCard(item))
            {
                return false;
            }
            TheBinder binder = GetOpenBinder(player);
            if (binder == null || !binder.StoreCard(item))
                return false;
            SoundEngine.PlaySound(
                SoundID.MenuTick,
                player.Center
            );
            RefreshIfOpen(binder);
            return true;
        }

        public static void Close()
        {
            if (Main.dedServ)
                return;
            BinderStorageSystem system =
                ModContent.GetInstance<BinderStorageSystem>();
            if (system._userInterface?.CurrentState == null)
                return;
            system._userInterface.SetState(null);
            SoundEngine.PlaySound(SoundID.MenuClose);
        }

        public override void Load()
        {
            if (Main.dedServ)
                return;
            _userInterface = new UserInterface();
            _ui = new BinderStorageUI();
            _ui.Activate();
        }

        public override void Unload()
        {
            _userInterface = null;
            _ui = null;
        }

        public override void UpdateUI(GameTime gameTime)
        {
            _lastUpdateUiGameTime = gameTime;
            if (_userInterface?.CurrentState != null)
                _userInterface.Update(gameTime);
        }

        public override void ModifyInterfaceLayers(
            List<GameInterfaceLayer> layers)
        {
            int logicIndex = layers.FindIndex(layer =>
                layer.Name.Equals(
                    "Vanilla: Interface Logic 1",
                    StringComparison.Ordinal
                ));
            if (logicIndex != -1)
            {
                layers.Insert(
                    logicIndex,
                    new LegacyGameInterfaceLayer(
                        "NaturiumMod: The Binder Inventory Interaction",
                        () =>
                        {
                            HandleBinderInventoryInteraction();
                            return true;
                        },
                        InterfaceScaleType.UI
                    )
                );
            }
            int mouseTextIndex = layers.FindIndex(layer =>
                layer.Name.Equals(
                    "Vanilla: Mouse Text",
                    StringComparison.Ordinal
                ));
            if (mouseTextIndex != -1)
            {
                layers.Insert(
                    mouseTextIndex,
                    new LegacyGameInterfaceLayer(
                        "NaturiumMod: The Binder UI",
                        () =>
                        {
                            if (_userInterface?.CurrentState != null)
                            {
                                _userInterface.Draw(
                                    Main.spriteBatch,
                                    _lastUpdateUiGameTime
                                );
                            }
                            return true;
                        },
                        InterfaceScaleType.UI
                    )
                );
            }
        }

        private static Rectangle GetInventorySlotBounds(int index)
        {
            float scale = Main.inventoryScale;
            float slotStep = 56f * scale;
            int slotSize = (int)(52f * scale);
            int column = index % 10;
            int row = index / 10;
            const float inventoryStartX = 20f;
            const float inventoryStartY = 20f;
            int x = (int)(inventoryStartX + column * slotStep);
            int y = (int)(inventoryStartY + row * slotStep);
            return new Rectangle(x, y, slotSize, slotSize);
        }

        private void HandleBinderInventoryInteraction()
        {
            if (Main.gameMenu ||
                !Main.playerInventory ||
                Main.LocalPlayer == null)
            {
                return;
            }
            Player player = Main.LocalPlayer;
            if (!player.active)
                return;
            const int MainInventorySlots = 50;
            // Shift-right-click depositing is handled by the card's
            // GlobalItem inventory-right-click hooks, not guessed slot input.
            for (int i = 0; i < MainInventorySlots; i++)
            {
                Item slotItem = player.inventory[i];
                if (slotItem.IsAir ||
                    slotItem.ModItem is not TheBinder binder)
                {
                    continue;
                }
                Rectangle slotBounds = GetInventorySlotBounds(i);
                if (!slotBounds.Contains(Main.mouseX, Main.mouseY))
                    continue;
                player.mouseInterface = true;
                // Retain the existing left-click behavior.
                if (Main.mouseLeft && Main.mouseLeftRelease)
                {
                    if (Main.mouseItem.IsAir)
                    {
                        Main.mouseLeftRelease = false;
                        Open(binder);
                        return;
                    }
                    if (TheBinder.IsCard(Main.mouseItem))
                    {
                        Main.mouseLeftRelease = false;
                        if (binder.StoreCard(Main.mouseItem))
                        {
                            Main.mouseItem.TurnToAir();
                            SoundEngine.PlaySound(
                                SoundID.MenuTick,
                                player.Center
                            );
                            RefreshIfOpen(binder);
                        }
                        return;
                    }
                }
            }
        }
    }

    internal class BinderStorageUI : UIState
    {
        private UIPanel _panel;
        private UIList _cardList;
        private UIScrollbar _scrollbar;
        private UITextPanel<string> _sortButton;
        private UITextPanel<string> _dropArea;
        private UITextPanel<string> _autoStoreButton;
        private UIText _autoStoreLabel;
        private UIText _autoStoreState;
        private UIText _title;
        private UIText _countText;
        private bool _alphabetical;
        private bool _draggingPanel;
        private Vector2 _lastDragMouse;
        private long _lastStorageRevision = -1;
        public TheBinder Binder { get; private set; }

        public bool IsMouseOverPanel()
        {
            return _panel != null &&
                _panel.ContainsPoint(Main.MouseScreen);
        }

        public override void OnInitialize()
        {
            _panel = new UIPanel();
            _panel.SetPadding(12f);
            _panel.Width.Set(570f, 0f);
            _panel.Height.Set(490f, 0f);
            _panel.HAlign = 0.5f;
            _panel.VAlign = 0.5f;
            _panel.OnLeftMouseDown += BeginPanelDrag;
            _panel.OnLeftMouseUp += EndPanelDrag;
            Append(_panel);
            _title = new UIText("THE BINDER", 1.0f);
            _title.HAlign = 0.5f;
            _title.Top.Set(45f, 0f);
            _title.Height.Set(28f, 0f);
            _panel.Append(_title);
            _sortButton = new UITextPanel<string>(
                "Sort: Recent", 0.8f
            );
            _sortButton.Left.Set(0f, 0f);
            _sortButton.Top.Set(0f, 0f);
            _sortButton.Width.Set(130f, 0f);
            _sortButton.Height.Set(34f, 0f);
            _sortButton.OnLeftClick += (_, _) =>
            {
                _alphabetical = !_alphabetical;
                _sortButton.SetText(
                    _alphabetical ? "Sort: A-Z" : "Sort: Recent"
                );
                RefreshRows();
            };
            _panel.Append(_sortButton);
            _dropArea = new UITextPanel<string>(
                "Drop here to store", 0.75f
            );
            _dropArea.Left.Set(138f, 0f);
            _dropArea.Top.Set(0f, 0f);
            _dropArea.Width.Set(220f, 0f);
            _dropArea.Height.Set(34f, 0f);
            _dropArea.OnLeftClick += (_, _) => StoreMouseCard();
            _dropArea.OnRightClick += (_, _) => StoreMouseCard();
            _panel.Append(_dropArea);
            _autoStoreButton = new UITextPanel<string>(
                "", 0.65f
            );
            _autoStoreButton.Left.Set(365f, 0f);
            _autoStoreButton.Top.Set(0f, 0f);
            _autoStoreButton.Width.Set(140f, 0f);
            _autoStoreButton.Height.Set(34f, 0f);
            _autoStoreButton.OnLeftClick += (_, _) => ToggleAutoStore();
            _panel.Append(_autoStoreButton);
            float labelWidth =
                FontAssets.MouseText.Value
                    .MeasureString("Auto-store:").X * 0.65f;
            float onWidth =
                FontAssets.MouseText.Value
                    .MeasureString("ON").X * 0.65f;
            float offWidth =
                FontAssets.MouseText.Value
                    .MeasureString("OFF").X * 0.65f;
            float statusWidth = Math.Max(onWidth, offWidth);
            float gap = 4f;
            float combinedWidth =
                labelWidth + gap + statusWidth;
            // Slight left adjustment compensates for the button's inner padding.
            float textStartX =
                (140f - combinedWidth) * 0.5f - 6f;
            _autoStoreLabel = new UIText(
                "Auto-store:", 0.65f
            );
            _autoStoreLabel.Left.Set(textStartX, 0f);
            _autoStoreLabel.VAlign = 0.5f;
            _autoStoreButton.Append(_autoStoreLabel);
            _autoStoreState = new UIText("OFF", 0.65f);
            _autoStoreState.Left.Set(
                textStartX + labelWidth + gap,
                0f
            );
            _autoStoreState.VAlign = 0.5f;
            _autoStoreButton.Append(_autoStoreState);
            UpdateAutoStoreButtonText();
            UITextPanel<string> closeButton =
                new UITextPanel<string>("X", 0.8f);
            closeButton.Left.Set(510f, 0f);
            closeButton.Top.Set(0f, 0f);
            closeButton.Width.Set(34f, 0f);
            closeButton.Height.Set(34f, 0f);
            closeButton.TextColor = new Color(255, 55, 55);
            closeButton.BackgroundColor = new Color(75, 20, 20);
            closeButton.BorderColor = new Color(200, 45, 45);
            closeButton.OnLeftClick += (_, _) =>
                BinderStorageSystem.Close();
            _panel.Append(closeButton);
            _countText = new UIText("0 cards stored", 0.75f);
            _countText.HAlign = 0.5f;
            _countText.Top.Set(78f, 0f);
            _countText.Height.Set(20f, 0f);
            _panel.Append(_countText);
            _cardList = new UIList();
            _cardList.Left.Set(0f, 0f);
            _cardList.Top.Set(104f, 0f);
            _cardList.Width.Set(-24f, 1f);
            _cardList.Height.Set(-116f, 1f);
            _cardList.ListPadding = 4f;
            _cardList.ManualSortMethod = _ => { };
            _panel.Append(_cardList);
            _scrollbar = new UIScrollbar();
            _scrollbar.Left.Set(-18f, 1f);
            _scrollbar.Top.Set(104f, 0f);
            _scrollbar.Height.Set(-116f, 1f);
            _scrollbar.Width.Set(16f, 0f);
            _panel.Append(_scrollbar);
            _cardList.SetScrollbar(_scrollbar);
        }

        public void SetBinder(TheBinder binder)
        {
            Binder = binder;
            _alphabetical = false;
            _lastStorageRevision = -1;
            _sortButton?.SetText("Sort: Recent");
            UpdateAutoStoreButtonText();
            RefreshRows();
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (_panel != null && _panel.ContainsPoint(Main.MouseScreen))
                Main.LocalPlayer.mouseInterface = true;
            if (_draggingPanel)
            {
                if (!Main.mouseLeft)
                {
                    _draggingPanel = false;
                }
                else
                {
                    Vector2 currentMouse = Main.MouseScreen;
                    Vector2 delta = currentMouse - _lastDragMouse;
                    if (delta != Vector2.Zero)
                    {
                        _panel.Left.Pixels += delta.X;
                        _panel.Top.Pixels += delta.Y;
                        _lastDragMouse = currentMouse;
                        _panel.Recalculate();
                        KeepPanelOnScreen();
                    }
                }
            }
            // Catch storage changes caused by pack auto-storage or other
            // code paths, even if they did not directly refresh this UI.
            if (Binder != null &&
                Binder.StorageRevision != _lastStorageRevision)
            {
                RefreshRows();
            }
            UpdateAutoStoreButtonText();
        }

        private void UpdateAutoStoreButtonText()
        {
            if (Binder == null || _autoStoreState == null)
                return;
            bool enabled = Binder.AutoStoreCards;
            _autoStoreState.SetText(enabled ? "ON" : "OFF");
            _autoStoreState.TextColor = enabled
                ? new Color(70, 230, 100)
                : new Color(255, 75, 75);
            _autoStoreState.Recalculate();
        }

        private void BeginPanelDrag(
            UIMouseEvent evt,
            UIElement listeningElement)
        {
            _draggingPanel = true;
            _lastDragMouse = Main.MouseScreen;
            Main.LocalPlayer.mouseInterface = true;
        }

        private void EndPanelDrag(
            UIMouseEvent evt,
            UIElement listeningElement)
        {
            _draggingPanel = false;
        }

        private void KeepPanelOnScreen()
        {
            if (_panel == null)
                return;
            CalculatedStyle dimensions = _panel.GetDimensions();
            float adjustX = 0f;
            float adjustY = 0f;
            if (dimensions.X < 0f)
                adjustX = -dimensions.X;
            else if (dimensions.X + dimensions.Width > Main.screenWidth)
                adjustX = Main.screenWidth - (dimensions.X + dimensions.Width);
            if (dimensions.Y < 0f)
                adjustY = -dimensions.Y;
            else if (dimensions.Y + dimensions.Height > Main.screenHeight)
                adjustY = Main.screenHeight - (dimensions.Y + dimensions.Height);
            if (adjustX != 0f || adjustY != 0f)
            {
                _panel.Left.Pixels += adjustX;
                _panel.Top.Pixels += adjustY;
                _panel.Recalculate();
            }
        }

        private void ToggleAutoStore()
        {
            if (Binder == null || Main.LocalPlayer == null)
                return;
            Binder.ToggleAutoStore(Main.LocalPlayer);
            UpdateAutoStoreButtonText();
        }

        public void RefreshRows()
        {
            if (_cardList == null || Binder == null)
                return;
            _cardList.Clear();
            IEnumerable<Item> ordered = Binder.StoredCards
                .Where(item => item != null && !item.IsAir);
            if (_alphabetical)
            {
                ordered = ordered
                    .OrderBy(
                        item => item.Name,
                        StringComparer.CurrentCultureIgnoreCase
                    )
                    .ThenBy(item => item.type);
            }
            List<UIElement> rows = new List<UIElement>();
            foreach (Item item in ordered)
                rows.Add(new BinderCardRow(item, RetrieveCard));
            if (rows.Count == 0)
                rows.Add(new BinderEmptyRow());
            _cardList.AddRange(rows);
            _cardList.Recalculate();
            long count = Binder.StoredCards
                .Where(item => item != null && !item.IsAir)
                .Sum(item => (long)Math.Max(0, item.stack));
            _countText?.SetText(
                $"{count:N0} card{(count == 1 ? string.Empty : "s")} stored"
            );
            _countText?.Recalculate();
            _lastStorageRevision = Binder.StorageRevision;
        }

        private void StoreMouseCard()
        {
            if (Binder == null ||
                Main.LocalPlayer == null ||
                Main.mouseItem.IsAir ||
                !TheBinder.IsCard(Main.mouseItem))
            {
                return;
            }
            if (Binder.StoreCard(Main.mouseItem))
            {
                Main.mouseItem.TurnToAir();
                SoundEngine.PlaySound(
                    SoundID.MenuTick,
                    Main.LocalPlayer.Center
                );
                RefreshRows();
            }
        }

        private void RetrieveCard(Item storedItem, bool entireStack)
        {
            if (Binder == null)
                return;
            if (!Binder.RemoveCard(
                    storedItem,
                    entireStack,
                    out Item withdrawn))
            {
                return;
            }
            Player player = Main.LocalPlayer;
            Item leftover = player.GetItem(
                player.whoAmI,
                withdrawn,
                GetItemSettings.InventoryUIToInventorySettings
            );
            if (!leftover.IsAir)
            {
                player.QuickSpawnClonedItem(
                    player.GetSource_Misc("TheBinderWithdraw"),
                    leftover
                );
            }
            SoundEngine.PlaySound(
                SoundID.MenuTick,
                player.Center
            );
            RefreshRows();
        }
    }

    internal class BinderCardRow : UIElement
    {
        private readonly Item _item;
        private readonly Action<Item, bool> _retrieve;

        public BinderCardRow(
            Item item,
            Action<Item, bool> retrieve)
        {
            _item = item;
            _retrieve = retrieve;
            Height.Set(44f, 0f);
            Width.Set(0f, 1f);
            OnLeftClick += (_, _) =>
                _retrieve?.Invoke(_item, false);
            OnRightClick += (_, _) =>
                _retrieve?.Invoke(_item, true);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle d = GetDimensions();
            Rectangle bounds = new Rectangle(
                (int)d.X,
                (int)d.Y,
                (int)d.Width,
                (int)d.Height
            );
            spriteBatch.Draw(
                TextureAssets.MagicPixel.Value,
                bounds,
                IsMouseHovering
                    ? new Color(90, 90, 120, 220)
                    : new Color(45, 45, 60, 190)
            );
            if (_item == null || _item.IsAir)
                return;
            Main.DrawItemIcon(
                spriteBatch,
                _item,
                new Vector2(d.X + 25f, d.Y + 22f),
                Color.White,
                32f
            );
            string displayName = _item.stack > 1
                ? $"{_item.Name} (x{_item.stack:N0})"
                : _item.Name;
            Utils.DrawBorderString(
                spriteBatch,
                displayName,
                new Vector2(d.X + 48f, d.Y + 12f),
                Color.White,
                0.8f
            );
            Utils.DrawBorderString(
                spriteBatch,
                "Left: One   Right: All",
                new Vector2(d.X + d.Width - 140f, d.Y + 13f),
                Color.LightGray,
                0.65f
            );
        }
    }

    internal class BinderEmptyRow : UIElement
    {

        public BinderEmptyRow()
        {
            Height.Set(44f, 0f);
            Width.Set(0f, 1f);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            CalculatedStyle d = GetDimensions();
            Utils.DrawBorderString(
                spriteBatch,
                "No cards stored yet. Drag a card onto The Binder or drop one above.",
                new Vector2(d.X + 8f, d.Y + 12f),
                Color.LightGray,
                0.75f
            );
        }
    }

    // Enables Shift + right-click storage while the Binder UI is open.
    // InstancePerEntity is important: the pending-store flag belongs to the
    // individual inventory item being right-clicked, not every card of that type.
    public class BinderShiftRightClickGlobalItem : GlobalItem
    {
        private bool _storedByBinderRightClick;

        public override bool InstancePerEntity => true;

        public override bool CanRightClick(Item item)
        {
            if (item == null || item.IsAir || item.ModItem == null)
                return false;

            return TheBinder.IsCard(item) &&
                BinderStorageSystem.CanShiftRightClickStore(Main.LocalPlayer);
        }

        public override void RightClick(Item item, Player player)
        {
            // Preserve a card's own right-click ability. Shift-deposit is only
            // supplied for cards which do not already define a right-click action.
            if (item?.ModItem != null && item.ModItem.CanRightClick())
                return;

            _storedByBinderRightClick =
                BinderStorageSystem.TryShiftRightClickStore(player, item);
        }

        public override bool ConsumeItem(Item item, Player player)
        {
            if (!_storedByBinderRightClick)
                return true;

            _storedByBinderRightClick = false;
            item.TurnToAir();

            // The whole stack has already been copied into the Binder.
            // Returning false prevents ItemLoader from consuming it a second time.
            return false;
        }
    }
}
