using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace NaturiumMod.Content.Tiles.Furniture;

public class NaturiumChestTile : ModTile
{
    public static LocalizedText LockedText { get; private set; }
    public override string Texture =>
        "NaturiumMod/Assets/Tiles/NaturiumChestTile";
    
    public override void SetStaticDefaults()
    {
        Main.tileSpelunker[Type] = true;
        Main.tileContainer[Type] = true;
        Main.tileShine2[Type] = true;
        Main.tileShine[Type] = 1200;
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileOreFinderPriority[Type] = 500;
        TileID.Sets.BasicChest[Type] = true;
        TileID.Sets.DisableSmartCursor[Type] = true;
        TileID.Sets.AvoidedByNPCs[Type] = true;
        TileID.Sets.InteractibleByNPCs[Type] = true;
        TileID.Sets.IsAContainer[Type] = true;
        TileID.Sets.FriendlyFairyCanLureTo[Type] = true;
        TileID.Sets.GeneralPlacementTiles[Type] = false;


        AdjTiles = [TileID.Containers];
        VanillaFallbackOnModDeletion = TileID.Containers;

        // Other tiles with just one map entry use CreateMapEntryName() to use the default translationkey, "MapEntry"
        // Since ExampleChest needs multiple, we register our own MapEntry keys
        AddMapEntry(new Color(0, 141, 63), this.GetLocalization("MapEntry0"), MapChestName);
        AddMapEntry(new Color(0, 141, 63), this.GetLocalization("MapEntry1"), MapChestName);

        // Style 1 is ExampleChest when locked. We want that tile style to drop the ExampleChest item as well. Use the Chest Lock item to lock this chest.
        // No item places ExampleChest in the locked style, so the automatically determined item drop is unknown, this is why RegisterItemDrop is necessary in this situation.
        RegisterItemDrop(ModContent.ItemType<NaturiumChest>(), 1);
        // Sometimes mods remove content, such as tile styles, or tiles accidentally get corrupted. We can, if desired, register a fallback item for any tile style that doesn't have an automatically determined item drop. This is done by omitting the tileStyles parameter.
        RegisterItemDrop(ItemID.Chest);

        // Placement
        TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
        TileObjectData.newTile.Origin = new Point16(0, 1);
        TileObjectData.newTile.CoordinateHeights = [16, 18];
        TileObjectData.newTile.HookCheckIfCanPlace = new PlacementHook(Chest.FindEmptyChest, -1, 0, true);
        TileObjectData.newTile.HookPostPlaceMyPlayer = new PlacementHook(Chest.AfterPlacement_Hook, -1, 0, false);
        TileObjectData.newTile.AnchorInvalidTiles = [
            TileID.MagicalIceBlock,
            TileID.Boulder,
            TileID.BouncyBoulder,
            TileID.LifeCrystalBoulder,
            TileID.RollingCactus
        ];
        TileObjectData.newTile.StyleHorizontal = true;
        TileObjectData.newTile.LavaDeath = false;
        TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, TileObjectData.newTile.Width, 0);
        TileObjectData.addTile(Type);

        LockedText = this.GetLocalization("Locked");
    }



    public override ushort GetMapOption(int i, int j) =>
        (ushort)(Main.tile[i, j].TileFrameX / 36);

    public override LocalizedText DefaultContainerName(int frameX, int frameY) =>
        this.GetLocalization("MapEntry" + frameX / 36);

    public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) =>
        true;

    public override bool IsLockedChest(int i, int j) =>
        Main.tile[i, j].TileFrameX / 36 == 1;

    public override bool UnlockChest(int i, int j, ref short frameXAdjustment, ref int dustType, ref bool manual) =>
        true;

    // We need to return true only if the tile style is the unlocked variant of a chest that supports locking.
    // We can check other conditions as well, such as how biome chests can't be locked until Plantera is defeated
    public override bool LockChest(int i, int j, ref short frameXAdjustment, ref bool manual) =>
        TileObjectData.GetTileStyle(Main.tile[i, j]) == 0;

    public static string MapChestName(string name, int i, int j)
    {
        Tile tile = Main.tile[i, j];
        Point tileCoordinate = GetChestTopLeft(tile, i, j);

        int chest = Chest.FindChest(tileCoordinate.X, tileCoordinate.Y);
        if (chest < 0)
        {
            return Language.GetTextValue("LegacyChestType.0");
        }
        return Main.chest[chest].name == string.Empty ? name : $"{name}: {Main.chest[chest].name}";
    }

    public override void NumDust(int i, int j, bool fail, ref int num)
    {
        num = 1;
    }

    public override void KillMultiTile(int i, int j, int frameX, int frameY)
    {
        // We override KillMultiTile to handle additional logic other than the item drop. In this case, unregistering the Chest from the world
        Chest.DestroyChest(i, j);
    }

    public override bool RightClick(int i, int j)
    {
        Main.mouseRightRelease = false;
        Tile tile = Main.tile[i, j];
        Point tileCoordinate = GetChestTopLeft(tile, i, j);
        Player player = Main.LocalPlayer;

        player.CloseSign();
        player.SetTalkNPC(-1);
        Main.npcChatCornerItem = 0;
        Main.npcChatText = "";
        if (Main.editChest)
        {
            SoundEngine.PlaySound(SoundID.MenuTick);
            Main.editChest = false;
            Main.npcChatText = string.Empty;
        }

        if (player.editedChestName)
        {
            NetMessage.SendData(MessageID.SyncPlayerChest, text: NetworkText.FromLiteral(Main.chest[player.chest].name), number: player.chest, number2: 1f);
            player.editedChestName = false;
        }

        bool isLocked = Chest.IsLocked(tileCoordinate.X, tileCoordinate.Y);
        if (Main.netMode == NetmodeID.MultiplayerClient && !isLocked)
        {
            if (tileCoordinate.X == player.chestX && tileCoordinate.Y == player.chestY && player.chest != -1)
            {
                player.chest = -1;
                Recipe.FindRecipes();
                SoundEngine.PlaySound(SoundID.MenuClose);
            }
            else
            {
                NetMessage.SendData(MessageID.RequestChestOpen, number: tileCoordinate.X, number2: tileCoordinate.Y);
                Main.stackSplit = 600;
            }

            return true;
        }

        if (isLocked)
        {
            // Make sure to change the code in UnlockChest if you don't want the chest to only unlock at night.
            int key = ModContent.ItemType<NaturiumKey>();
            if (player.HasItemInInventoryOrOpenVoidBag(key) && Chest.Unlock(tileCoordinate.X, tileCoordinate.Y) && player.ConsumeItem(key, includeVoidBag: true) && Main.netMode == NetmodeID.MultiplayerClient)
            {
                // The 1 value of the number2 parameter is for unlocking chests.
                NetMessage.SendData(MessageID.LockAndUnlock, number2: 1f, number3: tileCoordinate.X, number4: tileCoordinate.Y);
            }

            return true;
        }

        int chest = Chest.FindChest(tileCoordinate.X, tileCoordinate.Y);
        if (chest == -1)
        {
            return true;
        }

        Main.stackSplit = 600;
        if (chest == player.chest)
        {
            player.chest = -1;
            SoundEngine.PlaySound(SoundID.MenuClose);
        }
        else
        {
            SoundEngine.PlaySound(player.chest < 0 ? SoundID.MenuOpen : SoundID.MenuTick);
            player.OpenChest(tileCoordinate.X, tileCoordinate.Y, chest);
        }
        Recipe.FindRecipes();

        return true;
    }

    public override void MouseOver(int i, int j)
    {
        Player player = Main.LocalPlayer;
        Tile tile = Main.tile[i, j];
        Point tileCoordinate = GetChestTopLeft(tile, i, j);

        int chest = Chest.FindChest(tileCoordinate.X, tileCoordinate.Y);

        player.noThrow = 2;
        player.cursorItemIconID = -1;
        player.cursorItemIconEnabled = true;
        if (chest < 0)
        {
            player.cursorItemIconText = Language.GetTextValue("LegacyChestType.0");
            return;
        }

        string defaultName = TileLoader.DefaultContainerName(tile.TileType, tile.TileFrameX, tile.TileFrameY); // This gets the ContainerName text for the currently selected language
        player.cursorItemIconText = Main.chest[chest].name.Length > 0 ? Main.chest[chest].name : defaultName;
        if (player.cursorItemIconText != defaultName)
        {
            return;
        }

        player.cursorItemIconID = ModContent.ItemType<NaturiumChest>();
        if (Main.tile[tileCoordinate.X, tileCoordinate.Y].TileFrameX / 36 == 1)
        {
            player.cursorItemIconID = ModContent.ItemType<NaturiumKey>();
        }

        player.cursorItemIconText = "";
    }

    private static Point GetChestTopLeft(Tile tile, int i, int j)
    {
        Point tileCoordinate = new(i, j);
        if (tile.TileFrameX % 36 != 0)
        {
            tileCoordinate.X--;
        }
        if (tile.TileFrameY != 0)
        {
            tileCoordinate.Y--;
        }
        return tileCoordinate;
    }

    public override void MouseOverFar(int i, int j)
    {
        MouseOver(i, j);
        Player player = Main.LocalPlayer;
        if (player.cursorItemIconText == "")
        {
            player.cursorItemIconEnabled = false;
            player.cursorItemIconID = ItemID.None;
        }
    }
}
