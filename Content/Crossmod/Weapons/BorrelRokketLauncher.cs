using Microsoft.Xna.Framework;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Crossmod.Weapons
{
    public class BorrelRokketLauncher : ModItem
    {
        public override string Texture => "NaturiumMod/Assets/Items/Weapons/BorreloadLauncher";

        public override void SetDefaults()
        {
            Item.width = 60;
            Item.height = 26;

            // Basic stats
            Item.damage = 65;
            Item.DamageType = DamageClass.Ranged;
            Item.knockBack = 4f;
            Item.crit = 4;

            Item.useTime = 32;
            Item.useAnimation = 32;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.autoReuse = true;

            Item.value = Item.buyPrice(gold: 10);
            Item.rare = ItemRarityID.LightRed;

            // Ammo & shooting
            Item.useAmmo = AmmoID.Rocket;
            Item.shoot = ProjectileID.RocketI;
            Item.shootSpeed = 10f;

            // Sound
            Item.UseSound = SoundID.Item11;
        }

        public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockBack)
        {
            damage = (int)(damage * 1.10f);
            velocity *= 1.05f;
            return true;
        }

        public override void AddRecipes()
        {
            if (!ModLoader.TryGetMod("Consolaria", out Mod consolaria))
                return;

            // Correct internal name: SoulofBlight
            if (!consolaria.TryFind<ModItem>(
                "SoulofBlight",
                out ModItem soulOfBlight))
            {
                Mod.Logger.Warn(
                    "Failed to find Consolaria's SoulofBlight item."
                );

                return;
            }

            CreateRecipe()
                .AddIngredient(ModContent.ItemType<Qliphite>(), 10)
                .AddIngredient(ModContent.ItemType<InfusedNaturiumGunParts>(), 1)
                .AddIngredient(ItemID.RocketLauncher, 1)
                .AddIngredient(soulOfBlight.Type, 10)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
