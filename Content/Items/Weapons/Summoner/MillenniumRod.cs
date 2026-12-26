using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Projectiles.Melee;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Summoner;

public class MillenniumRod : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Millennium/MillenniumRod";

    public override void SetDefaults()
    {
        Item.width = 32;
        Item.height = 32;

        Item.useTime = 25;
        Item.useAnimation = 25;

        Item.useStyle = ItemUseStyleID.Shoot;

        Item.rare = ItemRarityID.Yellow;
        Item.noMelee = true;
        Item.DamageType = DamageClass.Summon;

        Item.mana = 10;
        Item.value = Item.buyPrice(gold: 5);

        Item.damage = 10;
        Item.knockBack = 2f;

        Item.buffType = ModContent.BuffType<MillenniumRodBuff>();
        Item.shoot = ModContent.ProjectileType<MillenniumEye>();

        // We handle the projectile/summon ourselves in Shoot().
        Item.shootSpeed = 0f;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
        .AddIngredient(ModContent.ItemType<MillenniumPiece>(), 15)
        .AddIngredient(ItemID.CrimsonRod, 1)
        .AddIngredient(ItemID.Amber, 10)
        .AddTile(TileID.Anvils)
        .Register();
    }

    public override bool AltFunctionUse(Player player) =>
        true;

    public override Vector2? HoldoutOffset() =>
        new Vector2(-6f, 0f);

    public override bool CanUseItem(Player player) =>
        true; // Don't perform right-click effect here. We want Terraria to use the item so the rod is displayed during the use animation.

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int projectileType, int damage, float knockback)
    {
        if (player.altFunctionUse == 2)
        {
            DoConfusionPulse(player);
            return false;
        }

        player.AddBuff(Item.buffType, 2);
        Projectile.NewProjectile(source, player.Center, Vector2.Zero, projectileType, damage, knockback, player.whoAmI);
        SoundEngine.PlaySound(SoundID.Item44 with { Volume = 0.8f, Pitch = -0.1f }, player.Center);

        return false;
    }

    private void DoConfusionPulse(Player player)
    {
        const float PulseRadius = 300f;

        if (player.HasBuff(BuffID.Slow))
        {
            if (Main.myPlayer == player.whoAmI)
            {
                Main.NewText("The Millennium Rod needs time to recharge...", Color.Gray);
            }
            return;
        }

        foreach (NPC npc in Main.ActiveNPCs)
        {
            if (npc.CanBeChasedBy() && Vector2.Distance(npc.Center, player.Center) <= PulseRadius)
            {
                npc.AddBuff(BuffID.Confused, 180);
            }
        }

        player.AddBuff(BuffID.Slow, GameTicks.FromSeconds(5));
        SoundEngine.PlaySound(SoundID.Item27 with { Volume = 0.8f, Pitch = -0.2f }, player.Center);
    }
}

public class MillenniumRodBuff : ModBuff
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Millennium/MillenniumRodBuff";

    public override void SetStaticDefaults()
    {
        Main.buffNoTimeDisplay[Type] = true;
        Main.buffNoSave[Type] = true;
    }

    public override void Update(Player player, ref int buffIndex)
    {
        if (player.ownedProjectileCounts[ModContent.ProjectileType<MillenniumEye>()] > 0)
        {
            player.buffTime[buffIndex] = 18000;
            return;
        }
        player.DelBuff(buffIndex);
    }
}

public class MillenniumEye : ModProjectile
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Millennium/MillenniumEye";

    public override void SetStaticDefaults()
    {
        ProjectileID.Sets.MinionSacrificable[Type] = true;
        ProjectileID.Sets.MinionTargettingFeature[Type] = true;
    }

    public override void SetDefaults()
    {
        Projectile.width = 20;
        Projectile.height = 20;

        Projectile.friendly = false;
        Projectile.hostile = false;

        Projectile.minion = true;
        Projectile.minionSlots = 1f;

        Projectile.tileCollide = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 18000;

        Projectile.DamageType = DamageClass.Summon;
    }

    public override void AI()
    {
        // --- Orbit configuration (stable, equally spaced, smooth) ---
        const float baseOrbitRadius = 60f;   // distance from player
        const float rotationSpeed = 0.008f;  // radians per tick (tweak to taste)
        const float smoothing = 0.35f;       // 0-1 lerp factor for smooth movement

        Player player = Main.player[Projectile.owner];

        if (!player.HasBuff(ModContent.BuffType<MillenniumRodBuff>()))
        {
            Projectile.Kill();
            return;
        }

        // Keep buff alive and projectile alive
        player.AddBuff(ModContent.BuffType<MillenniumRodBuff>(), 2);
        Projectile.timeLeft = 2;

        // Collect owned MillenniumEye projectiles and sort by whoAmI for stable ordering
        List<int> owned = [];
        for (int i = 0; i < Main.maxProjectiles; i++)
        {
            Projectile p = Main.projectile[i];
            if (p.active && p.owner == Projectile.owner && p.type == Projectile.type)
            {
                owned.Add(p.whoAmI);
            }
        }

        owned.Sort();

        int count = owned.Count;
        if (count <= 0)
        {
            count = 1; // fallback
        }

        int myIndex = owned.IndexOf(Projectile.whoAmI);
        if (myIndex < 0)
        {
            myIndex = 0;
        }

        float step = MathHelper.TwoPi / count;
        float globalRotation = Main.GameUpdateCount * rotationSpeed;
        float angle = globalRotation + myIndex * step;

        Vector2 targetOffset = baseOrbitRadius * new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        Vector2 targetPos = player.Center + targetOffset;

        // Smoothly move to target position to avoid snapping/flicker
        Projectile.Center = Vector2.Lerp(Projectile.Center, targetPos, smoothing);

        // Optional: face outward toward movement/target
        Projectile.rotation = (targetPos - Projectile.Center).ToRotation();

        // Targeting and firing (kept behavior, cleaned)
        NPC target = FindTarget(player, 500f);
        if (target != null)
        {
            FireAtTarget(player, target);
        }
    }

    private NPC FindTarget(Player player, float range)
    {
        NPC closest = null;
        float dist = range;

        foreach (NPC npc in Main.ActiveNPCs)
        {
            if (!npc.CanBeChasedBy())
            {
                continue;
            }

            float d = Vector2.Distance(player.Center, npc.Center);
            if (d < dist)
            {
                dist = d;
                closest = npc;
            }
        }

        return closest;
    }

    private void FireAtTarget(Player player, NPC target)
    {
        if (Projectile.localAI[0] > 0)
        {
            Projectile.localAI[0]--;
            return;
        }

        Projectile.localAI[0] = 30;

        Vector2 velocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.UnitX) * 10f;

        SoundEngine.PlaySound(SoundID.Item20 with { Volume = 0.7f, Pitch = -0.2f }, Projectile.Center);
        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, velocity, ModContent.ProjectileType<ApophisProj>(), Projectile.originalDamage, 0f, player.whoAmI);
    }
}
