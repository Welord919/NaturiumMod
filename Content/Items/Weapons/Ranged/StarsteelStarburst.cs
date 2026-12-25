using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Ranged;

public class StarsteelStarburst : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Weapons/StarsteelStarburst";

    public override void SetDefaults()
    {
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.useAnimation = 12;
        Item.useTime = 12;
        Item.crit = 6;
        Item.width = 44;
        Item.height = 14;

        Item.UseSound = SoundID.Item40;
        Item.damage = 50;

        Item.noMelee = true;
        Item.value = Item.buyPrice(0, 1, 0, 0);
        Item.knockBack = 6.5f;
        Item.rare = ItemRarityID.Orange;
        Item.DamageType = DamageClass.Ranged;

        Item.shootSpeed = 14f;
        Item.useAmmo = AmmoID.Bullet;
        Item.shoot = ProjectileID.MeteorShot;
        Item.autoReuse = true;
    }

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int projectileType, int damage, float knockback)
    {
        // TODO: Confirm whether projectiles are supposed to be different based on ammo type, and if so, what ammo type, and what projectiles.
        
        if (source.AmmoItemIdUsed == ItemID.MusketBall)
        {
            projectileType = ProjectileID.StarCannonStar;
            velocity = velocity.RotatedByRandom(MathHelper.ToRadians(4f));
        }

        Projectile.NewProjectile(source, position, velocity, projectileType, damage, knockback, player.whoAmI);
        RecordBurstShot(player);

        return false; // Suppress the default spawn because we already spawned the projectile.
    }

    public override bool CanUseItem(Player player) =>
        player.GetModPlayer<StarsteelGunPlayer>().CooldownTicksRemaining <= 0;

    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ModContent.ItemType<Starsteel>(), 25)
        .AddIngredient(ItemID.IllegalGunParts, 1)
        .AddIngredient(ItemID.StarCannon, 1)
        .AddTile(TileID.Anvils)
        .Register();
    }

    private void RecordBurstShot(Player player)
    {
        StarsteelGunPlayer gunPlayer = player.GetModPlayer<StarsteelGunPlayer>();
        if (++gunPlayer.ShotsFiredInBurst >= 5)
        {
            gunPlayer.CooldownTicksRemaining = GameTicks.FromSeconds(2);
            gunPlayer.ShotsFiredInBurst = 0;
        }
    }
}

