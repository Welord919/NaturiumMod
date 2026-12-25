using Microsoft.Xna.Framework;
using NaturiumMod.Content.Items.Materials;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

public class EclipseTwinShooter : ModItem
{
    private int _HelixCharge = 0;

    public override string Texture =>
        "NaturiumMod/Assets/Items/Weapons/EclipseTwinShooter";

    public override void SetDefaults()
    {
        Item.width = 58;
        Item.height = 24;

        Item.damage = 35;
        Item.DamageType = DamageClass.Ranged;
        Item.knockBack = 2f;
        Item.crit = 4;

        Item.useTime = 13;
        Item.useAnimation = 13;
        Item.useStyle = ItemUseStyleID.Shoot;

        Item.autoReuse = true;
        Item.UseSound = SoundID.Item41;

        Item.shoot = ProjectileID.Bullet;
        Item.shootSpeed = 12f;
        Item.useAmmo = AmmoID.Bullet;

        Item.rare = ItemRarityID.LightRed;
        Item.value = Item.buyPrice(0, 4, 0, 0);
    }

    public override bool CanConsumeAmmo(Item ammo, Player player) =>
        Main.rand.NextFloat() >= 0.22f;

    public override bool CanUseItem(Player player)
    {
        // Increase fire rate as helix tightens
        int t = _HelixCharge;

        // useTime goes from 13 → 6
        Item.useTime = Utils.Clamp(13 - (t / 10), 6, 13);
        Item.useAnimation = Item.useTime;

        return base.CanUseItem(player);
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int projectileType, int damage, float knockback)
    {
        // Move spawn to barrel tip
        Vector2 muzzleOffset = Vector2.Normalize(velocity) * 40f;
        if (Collision.CanHit(position, 0, 0, position + muzzleOffset, 0, 0))
        {
            position += muzzleOffset;
        }

        // Increase helix charge while firing
        if (++_HelixCharge > 60)
        {
            _HelixCharge = 60;
        }

        // Helix angle goes from 30° → 5°
        float maxSpread = MathHelper.ToRadians(30f);
        float minSpread = MathHelper.ToRadians(5f);

        float spread = MathHelper.Lerp(maxSpread, minSpread, _HelixCharge / 60f);

        // Helix rotation offset
        float helixOffset = (float)(Main.GameUpdateCount * 0.25f);

        // Two bullets in opposite helix arcs
        Vector2 v1 = velocity.RotatedBy(spread * MathF.Sin(helixOffset));
        Vector2 v2 = velocity.RotatedBy(-spread * MathF.Sin(helixOffset));

        Projectile.NewProjectile(source, position, v1, projectileType, damage, knockback, player.whoAmI);
        Projectile.NewProjectile(source, position, v2, projectileType, damage, knockback, player.whoAmI);

        return false;
    }


    public override void HoldItem(Player player)
    {
        // If not firing, reset helix
        if (!player.controlUseItem)
        {
            _HelixCharge = 0;
        }
    }

    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ModContent.ItemType<Helshadium>(), 5)
        .AddIngredient(ModContent.ItemType<InfusedNaturiumGunParts>(), 1)
        .AddIngredient(ItemID.SoulofLight, 10)
        .AddIngredient(ItemID.SoulofNight, 10)
        .AddTile(TileID.MythrilAnvil)
        .Register();
    }
}
