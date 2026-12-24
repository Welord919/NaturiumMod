using Microsoft.Xna.Framework;
using NaturiumMod.Content.Cards.Tournament;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace NaturiumMod.Content.Items.Furniture;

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

        AddMapEntry(new Color(75, 35, 100), CreateMapEntryName());

        // Start with a wall-mounted painting object.
        TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);

        // Make the painting 2 tiles wide and 3 tiles tall.
        TileObjectData.newTile.Width = 2;
        TileObjectData.newTile.Height = 3;
        TileObjectData.newTile.Origin = new Point16(0, 2);
        TileObjectData.newTile.CoordinateHeights = [16, 16, 16];
        TileObjectData.newTile.AnchorWall = true;

        TileObjectData.addTile(Type);
    }

    public override void NearbyEffects(int i, int j, bool closer)
    {
        // Use the gameplay-effects pass, not the visual-effects pass.
        if (closer)
        {
            return;
        }

        Player player = Main.LocalPlayer;

        if (!player.active || player.dead || player.ghost)
        {
            return;
        }

        Tile tile = Main.tile[i, j];
        if (!tile.HasTile || tile.TileType != Type)
        {
            return;
        }

        // Find the top-left tile of this 2x3 painting.
        Point tilePosition = new(tile.TileFrameX / 18, tile.TileFrameY / 18);

        // Calculate the center of the entire painting.
        Vector2 paintingCenter = new((tilePosition.X + 1f) * 16f, (tilePosition.Y + 1.5f) * 16f);

        float rangePixels = RangeInTiles * 16f;

        if (Vector2.DistanceSquared(player.Center, paintingCenter) > rangePixels * rangePixels)
        {
            return;
        }

        ArchfiendPlayer archfiend = player.GetModPlayer<ArchfiendPlayer>();

        // Maintain a minimum of one stack without
        // increasing an existing stack count.
        if (archfiend.ArchfiendStacks < 1)
        {
            archfiend.TryAddArchfiendStack();
        }
    }
}
