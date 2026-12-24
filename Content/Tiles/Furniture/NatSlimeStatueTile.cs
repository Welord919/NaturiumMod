using Microsoft.Xna.Framework;
using NaturiumMod.Content.NPCs.Enemies;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace NaturiumMod.Content.Tiles.Furniture;

public class NatSlimeStatueTile : ModTile
{
    public override string Texture =>
        "NaturiumMod/Assets/Tiles/NatSlimeStatueTile";

    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileObsidianKill[Type] = true;
        TileID.Sets.DisableSmartCursor[Type] = true;
        TileID.Sets.IsAMechanism[Type] = true; // Ensures that this tile and connected pressure plate won't be removed during the "Remove Broken Traps" world-gen step
        AddMapEntry(new Color(200, 200, 200), CreateMapEntryName());
        TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
        TileObjectData.addTile(Type);
    }

    // This hook allows you to make anything happen when this statue is powered by wiring.
    // In this example, powering the statue either spawns a random coin with a 95% chance, or, with a 5% chance - a goldfish.
    public override void HitWire(int i, int j)
    {
        const int TileWidth = 2;
        const int TileHeight = 3;

        // Find the coordinates of top left tile bound through math
        Tile tile = Main.tile[i, j];
        Point tileCoordinate = new(tile.TileFrameX / 18, tile.TileFrameY / 18);

        // Here we call SkipWire on all tile coordinates covered by this tile. This ensures a wire signal won't run multiple times.
        for (int y = tileCoordinate.Y; y < tileCoordinate.Y + TileHeight; y++)
        {
            for (int x = tileCoordinate.X; x < tileCoordinate.X + TileWidth; x++)
            {
                Wiring.SkipWire(x, y);
            }
        }

        // Calculate the center of this tile to use as an entity spawning position.
        // Note that we use 0.65 for height because even though the statue takes 3 blocks, its appearance is shorter.
        Vector2 entitySpawnPosition = new((tileCoordinate.X + TileWidth * 0.5f) * 16, (tileCoordinate.Y + TileHeight * 0.65f) * 16);

        // This example shows both item spawning code and npc spawning code, you can use whichever code suits your mod
        // There is a 95% chance for item spawn and a 5% chance for npc spawn
        // If you want to make a item spawning statue, see below.
        EntitySource_TileUpdate entitySource = new(tileCoordinate.X, tileCoordinate.Y, context: "NatSlimeStatue");

        // If you want to make an NPC spawning statue, see below.
        int npcIndex = -1;

        // 30 is the time before it can be used again. NPC.MechSpawn checks nearby for other spawns to prevent too many spawns. 3 in immediate vicinity, 6 nearby, 10 in world.
        int spawnedNpcId = ModContent.NPCType<NaturiumSlime>();

        if (Wiring.CheckMech(tileCoordinate.X, tileCoordinate.Y, 30) && NPC.MechSpawn(entitySpawnPosition.X, entitySpawnPosition.Y, spawnedNpcId))
        {
            npcIndex = NPC.NewNPC(entitySource, (int)entitySpawnPosition.X, (int)entitySpawnPosition.Y - 12, spawnedNpcId);
        }

        if (npcIndex >= 0)
        {
            NPC npc = Main.npc[npcIndex];

            npc.value = 0f;
            npc.npcSlots = 0f;
            // Prevents Loot if NPCID.Sets.NoEarlymodeLootWhenSpawnedFromStatue and !Main.HardMode or NPCID.Sets.StatueSpawnedDropRarity != -1 and NextFloat() >= NPCID.Sets.StatueSpawnedDropRarity or killed by traps.
            // Prevents CatchNPC
            npc.SpawnedFromStatue = true;
        }
    }
}
