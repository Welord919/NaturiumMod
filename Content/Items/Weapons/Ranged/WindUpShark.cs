using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Ranged;

public class WindUpShark : ModItem
{
    private float _AimRotation = 0f;
    public override string Texture =>
        "NaturiumMod/Assets/Items/Shark/WindUpShark";

    public override void SetDefaults()
    {
        Item.width = 42;
        Item.height = 22;

        Item.useStyle = ItemUseStyleID.Shoot;
        Item.useAnimation = 30;
        Item.useTime = 30;
        Item.autoReuse = false;

        Item.channel = true;

        Item.DamageType = DamageClass.Ranged;
        Item.damage = 20;
        Item.knockBack = 2f;

        Item.shootSpeed = 12f;
        Item.shoot = ModContent.ProjectileType<SharkFinProjectile>();

        Item.noMelee = true;
        Item.useAmmo = AmmoID.None;

        Item.value = Item.buyPrice(silver: 70);
        Item.rare = ItemRarityID.Green;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ModContent.ItemType<NaturiumBar>(), 10)
        .AddIngredient(ModContent.ItemType<SharkFinBladesDamaged>(), 9)
        .AddIngredient(ItemID.SharkFin, 3)
        .AddTile(TileID.Anvils)
        .Register();
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int projectileType, int damage, float knockback) =>
        false; // Projectile is spawned when charge is released.

    public override Vector2? HoldoutOffset()
        => new Vector2(-5, 0);

    public override void HoldItem(Player player)
    {
        if (player.whoAmI != Main.myPlayer)
        {
            return;
        }

        Vector2 offsetToMouse = Main.MouseWorld - player.Center;
        WindUpSharkPlayer sharkPlayer = player.GetModPlayer<WindUpSharkPlayer>();

        if (player.channel)
        {
            // Keep item held
            player.itemTime = 2;
            player.itemAnimation = 2;

            if (sharkPlayer.Charge())
            {
                SoundEngine.PlaySound(SoundID.Unlock, player.Center);
            }
        }
        else
        {
            ReleaseCharge(player, sharkPlayer, offsetToMouse);
        }

        UpdateAimRotation(offsetToMouse);

        // Force correct facing direction
        player.direction = (offsetToMouse.X > 0f) ? 1 : -1;
        // Set rotation, flipping if facing left.
        player.itemRotation = player.direction != -1 ? _AimRotation : _AimRotation + MathHelper.Pi;
    }

    private void UpdateAimRotation(Vector2 offsetToMouse)
    {
        if (Main.gameMenu || Main.instance.IsActive)
        {
            _AimRotation = offsetToMouse.ToRotation();
        }
    }

    private void ReleaseCharge(Player player, WindUpSharkPlayer sharkPlayer, Vector2 offsetToMouse)
    {
        if (sharkPlayer.IsFullyCharged)
        {
            Projectile.NewProjectile(Item.GetSource_FromThis(), player.Center, Vector2.Zero, ModContent.ProjectileType<WindUpSharkBurst>(), Item.damage, Item.knockBack, player.whoAmI);
        }
        else if (sharkPlayer.IsPartiallyCharged)
        {
            Vector2 shotDirection = offsetToMouse.SafeNormalize(new Vector2(player.direction, 0f));
            Vector2 velocity = shotDirection * (Item.shootSpeed * 1.5f);
            SoundEngine.PlaySound(SoundID.Item40, player.Center);
            Projectile.NewProjectile(Item.GetSource_FromThis(), player.Center, velocity, ModContent.ProjectileType<SharkFinProjectile>(), Item.damage, Item.knockBack, player.whoAmI);
        }

        sharkPlayer.ResetCharge();
    }
}