using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NaturiumMod.Content.BuffsDebuffs;

namespace NaturiumMod.Content.NPCs.MiniBosses
{
    /// <summary>
    /// A torn flannel accessory dropped by Jason. Its bonuses are halved in
    /// direct daytime sunlight (the Solar Eclipse itself does not count as sunlight).
    /// Required texture: Assets/Items/Accessories/TornFlannel.png.
    /// </summary>
    public class TornShirt : ModItem
    {
        public override string Texture => "NaturiumMod/Assets/Items/Weapons/JasonShirt";

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 28;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(gold: 8);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            float multiplier = TornShirtPlayer.IsInDirectSunlight(player) ? 0.5f : 1f;

            player.endurance += 0.10f * multiplier;                       // 10% damage reduction
            player.lifeRegen += (int)(4f * multiplier);                  // 2 HP/sec normally; 1 in sunlight
            player.GetDamage(DamageClass.Melee) += 0.15f * multiplier;    // +15% melee damage
            player.GetAttackSpeed(DamageClass.Melee) += 0.15f * multiplier;
            player.GetCritChance(DamageClass.Melee) += 10f * multiplier;
            player.GetModPlayer<BleedProcPlayer>().TornShirtEquipped = true;
        }
    }
    public static class TornShirtPlayer
    {
        /// <summary>
        /// Detects direct sunlight using daytime, surface height, and a vertical
        /// scan for solid tiles above the player's center. Platforms do not block it.
        /// </summary>
        public static bool IsInDirectSunlight(Player player)
        {
            if (!Main.dayTime || Main.eclipse || !player.ZoneOverworldHeight)
                return false;

            int tileX = (int)(player.Center.X / 16f);
            int tileY = (int)(player.Center.Y / 16f);

            if (tileX < 0 || tileX >= Main.maxTilesX || tileY <= 0 || tileY >= Main.maxTilesY)
                return false;

            if (tileY >= Main.worldSurface)
                return false;

            for (int y = tileY - 1; y >= 0; y--)
            {
                Tile tile = Main.tile[tileX, y];
                if (tile != null && tile.HasTile &&
                    Main.tileSolid[tile.TileType] &&
                    !Main.tileSolidTop[tile.TileType])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
