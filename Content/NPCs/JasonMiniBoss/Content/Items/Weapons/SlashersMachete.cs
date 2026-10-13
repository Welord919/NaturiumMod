using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NaturiumMod.Content.Projectiles;

namespace NaturiumMod.Content.Items.Weapons
{
    /// <summary>
    /// A melee weapon that charges while the player holds left click,
    /// then lunges forward when released.
    /// Required texture: Assets/Items/Weapons/SlashersMachete.png.
    /// </summary>
    public class SlashersMachete : ModItem
    {
        public override string Texture => "NaturiumMod/Assets/Items/Weapons/JasonMachete";

        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.damage = 54;
            Item.DamageType = DamageClass.Melee;
            Item.knockBack = 7.5f;
            Item.crit = 8;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.channel = true;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.autoReuse = false;
            Item.shoot = ModContent.ProjectileType<SlashersMacheteChargeProjectile>();
            Item.shootSpeed = 0f;
            Item.UseSound = SoundID.Item1;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(gold: 8);
        }

        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] <= 0;
        }
    }
}
