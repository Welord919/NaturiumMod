
using Microsoft.Xna.Framework;
using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;
using NaturiumMod.Content.Cards.LOB;
using NaturiumMod.Content.Cards.Tournament;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace NaturiumMod.Content.Items.Paintings
{
    public class SummonedSkullPainting : ModItem
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Paintings/SummonedSkullPainting";

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(
                ModContent.TileType<SummonedSkullPaintingTile>()
            );

            Item.width = 32;
            Item.height = 48;
            Item.maxStack = 99;
            Item.rare = ItemRarityID.LightPurple;
            Item.value = Item.buyPrice(gold: 1);
        }
        public override void AddRecipes()
        {
            CreateRecipe(1)
                .AddIngredient(ModContent.ItemType<SummonedSkull>(), 1)
                .AddIngredient(ModContent.ItemType<DarkEssence>(), 10)
                .AddIngredient(ItemID.Bone, 100)
                .AddIngredient(ItemID.TatteredCloth, 5)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
    public class SummonedSkullPaintingTile : ModTile
    {
        private const float RangeInTiles = 50f;

        public override string Texture =>
            "NaturiumMod/Assets/Tiles/Paintings/SummonedSkullPainting";

        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileID.Sets.FramesOnKillWall[Type] = true;

            DustType = DustID.Bone;
            HitSound = SoundID.Dig;

            AddMapEntry(
                new Color(75, 35, 100),
                CreateMapEntryName()
            );

            // Start with a wall-mounted painting object.
            TileObjectData.newTile.CopyFrom(
                TileObjectData.Style3x3Wall
            );

            // Make the painting 2 tiles wide and 3 tiles tall.
            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 3;
            TileObjectData.newTile.Origin = new Point16(0, 2);
            TileObjectData.newTile.CoordinateHeights =
                new int[] { 16, 16, 16 };
            TileObjectData.newTile.AnchorWall = true;

            TileObjectData.addTile(Type);
        }

        public override void NearbyEffects(
            int i,
            int j,
            bool closer)
        {
            // Use the gameplay-effects pass, not the visual-effects pass.
            if (closer)
                return;

            Player player = Main.LocalPlayer;

            if (!player.active || player.dead || player.ghost)
                return;

            Tile tile = Main.tile[i, j];

            if (!tile.HasTile || tile.TileType != Type)
                return;

            // Find the top-left tile of this 2x3 painting.
            int left = i - tile.TileFrameX / 18;
            int top = j - tile.TileFrameY / 18;

            // Calculate the center of the entire painting.
            Vector2 paintingCenter = new Vector2(
                (left + 1f) * 16f,
                (top + 1.5f) * 16f
            );

            float rangePixels = RangeInTiles * 16f;

            if (Vector2.DistanceSquared(
                    player.Center,
                    paintingCenter
                ) > rangePixels * rangePixels)
            {
                return;
            }

            ArchfiendPlayer archfiend =
                player.GetModPlayer<ArchfiendPlayer>();

            // Maintain a minimum of one stack without
            // increasing an existing stack count.
            if (archfiend.ArchfiendStacks < 1)
            {
                archfiend.TryAddArchfiendStack();
            }
        }
    }
}
