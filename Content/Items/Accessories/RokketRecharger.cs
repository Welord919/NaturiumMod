
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Accessories
{
    public class RokketRecharger : ModItem
    {
        public override string Texture => "NaturiumMod/Assets/Items/Accessories/RokketRecharger";
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(gold: 5);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetAttackSpeed(DamageClass.Ranged) += 0.05f;
            player.GetModPlayer<RokketRechargerPlayer>().RokketRechargerEquipped = true;
        }
    }
    public class RokketRechargerGlobalItem : GlobalItem
    {
        public override float UseSpeedMultiplier(Item item, Player player)
        {
            if (!player.GetModPlayer<RokketRechargerPlayer>().RokketRechargerEquipped)
                return 1f;

            float multiplier = 1f;

            // Rocket launchers: additional 20% fire rate.
            if (item.useAmmo == AmmoID.Rocket)
                multiplier *= 1.20f;

            // Borrel and Rokket weapons: additional 10% fire rate.
            string internalName = item.ModItem?.Name ?? "";
            string displayName = item.Name ?? "";

            if (ContainsRokketName(internalName) ||
                ContainsRokketName(displayName))
            {
                multiplier *= 1.10f;
            }

            return multiplier;
        }

        private static bool ContainsRokketName(string name)
        {
            return name.Contains("Borrel", StringComparison.OrdinalIgnoreCase)
                || name.Contains("Rokket", StringComparison.OrdinalIgnoreCase);
        }
    }

    public class RokketRechargerPlayer : ModPlayer
    {
        public bool RokketRechargerEquipped;

        public override void ResetEffects()
        {
            RokketRechargerEquipped = false;
        }
    }
}
