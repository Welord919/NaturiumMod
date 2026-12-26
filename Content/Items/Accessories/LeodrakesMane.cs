using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;


namespace NaturiumMod.Content.Items.Accessories;

public class LeodrakesMane : ModItem
{
    public override string Texture => "NaturiumMod/Assets/Items/Accessories/LeodrakesMane";
    public override void SetDefaults()
    {
        Item.width = 28;
        Item.height = 28;
        Item.accessory = true;
        Item.rare = ItemRarityID.Orange;
        Item.value = Item.buyPrice(gold: 1);
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.GetModPlayer<LeodrakesManePlayer>().leodrakeManeEquipped = true;
    }
    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ModContent.ItemType<CharmBase>(), 1)
            .AddIngredient(ModContent.ItemType<CameliaPetal>(), 10)
            .AddIngredient(ModContent.ItemType<RoseIcon>(), 3)
            .AddTile(TileID.Anvils)
            .Register();
    }
}
public class LeodrakesManePlayer : ModPlayer
{
    public bool leodrakeManeEquipped;
    private int leodrakeCooldown = 0;

    public override void ResetEffects()
    {
        leodrakeManeEquipped = false;
    }

    public override void PostUpdate()
    {
        if (leodrakeCooldown > 0)
            leodrakeCooldown--;
    }

    public override void OnHurt(Player.HurtInfo hurtInfo)
    {
        if (!leodrakeManeEquipped)
            return;

        if (leodrakeCooldown > 0)
            return;

        leodrakeCooldown = 60; // 1 second cooldown

        // Sound
        SoundEngine.PlaySound(SoundID.Roar with { Volume = 0.8f, Pitch = 0.3f }, Player.Center);

        // Fire 5 projectiles in a circle
        int amount = 5;
        float speed = 8f;

        for (int i = 0; i < amount; i++)
        {
            float angle = MathHelper.TwoPi * i / amount;
            Vector2 velocity = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * speed;

            Projectile.NewProjectile(
                Player.GetSource_OnHurt(Player),
                Player.Center,
                velocity,
                ModContent.ProjectileType<LeodrakesManeProjectile>(),
                20,       // damage
                2f,       // knockback
                Player.whoAmI
            );
        }
    }
}