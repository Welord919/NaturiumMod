using Terraria;

namespace NaturiumMod.Content.NPCs.MiniBosses;

public static class TornShirtPlayer
{
  /// <summary>
  /// Detects direct sunlight using daytime, surface height, and a vertical
  /// scan for solid tiles above the player's center. Platforms do not block it.
  /// </summary>
  public static bool IsInDirectSunlight(Player player)
  {
    if (!Main.dayTime || Main.eclipse || !player.ZoneOverworldHeight)
    {
      return false;
    }

    int tileX = (int)(player.Center.X / 16f);
    int tileY = (int)(player.Center.Y / 16f);

    if (tileX < 0 || tileX >= Main.maxTilesX || tileY <= 0 || tileY >= Main.maxTilesY)
    {
      return false;
    }

    if (tileY >= Main.worldSurface)
    {
      return false;
    }

    for (int y = tileY - 1; y >= 0; y--)
    {
      Tile tile = Main.tile[tileX, y];
      if (tile != null && tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType])
      {
        return false;
      }
    }

    return true;
  }
}
