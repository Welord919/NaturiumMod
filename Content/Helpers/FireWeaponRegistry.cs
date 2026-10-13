using NaturiumMod.Content.Items.Cards;
using NaturiumMod.Content.Items.Cards.Fusion;
using NaturiumMod.Content.Items.Cards.Fusion.FusionCards;
using NaturiumMod.Content.Items.Cards.LOB.UltraRares;
using NaturiumMod.Content.Items.CardSpecific.Accessories;
using NaturiumMod.Content.Items.Weapons.Magic;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Helpers
{
    public static class FireWeaponRegistry
    {
        public static readonly HashSet<int> FireItems = new()
        {
            ItemID.Flamelash,
            ItemID.Flamethrower,
            ItemID.HelFire,
            ItemID.MoltenFury,
            ItemID.FieryGreatsword,
            ItemID.FlowerofFire,
            ItemID.InfernoFork,
            ItemID.MeteorStaff,
            ItemID.MoltenPickaxe,
            ItemID.MoltenHamaxe,
            ItemID.MoltenQuiver,
            ItemID.MoltenSkullRose,
            ItemID.MagmaStone,
            ItemID.Flamarang,
            ItemID.DD2FlameburstTowerT1Popper,
            ItemID.DD2FlameburstTowerT2Popper,
            ItemID.DD2FlameburstTowerT3Popper,
        };

        public static readonly HashSet<int> FireProjectiles = new()
        {
            ProjectileID.Flamelash,
            ProjectileID.FlamethrowerTrap,
            ProjectileID.Fireball,
            ProjectileID.Flames,
            ProjectileID.FireArrow,
            ProjectileID.HellfireArrow,
            ProjectileID.InfernoFriendlyBlast,
            ProjectileID.InfernoHostileBlast,
            ProjectileID.Meteor1,
            ProjectileID.Meteor2,
            ProjectileID.Meteor3,
            ProjectileID.Flamarang,
            ProjectileID.DD2FlameBurstTowerT1Shot,
            ProjectileID.DD2FlameBurstTowerT2Shot,
            ProjectileID.DD2FlameBurstTowerT3Shot,
        };

        public static void RegisterModdedFireItem(int itemType)
        {
            FireItems.Add(itemType);
        }

        public static void RegisterModdedFireProjectile(int projType)
        {
            FireProjectiles.Add(projType);
        }

        public static bool IsFireCard(Item item)
        {
            return WeaponTag.ItemTags.TryGetValue(item.type, out var tags) &&
                   tags.Contains("Fire");
        }

        public static bool IsFireProjectile(Projectile projectile)
        {
            return WeaponTagProj.ProjTags.TryGetValue(projectile.type, out var tags) &&
                   tags.Contains("Fire");
        }

        public static bool IsREBD(Item item)
        {
            return item.type == ModContent.ItemType<REBD>();
        }

        public static bool IsREBDProjectile(Projectile projectile)
        {
            return projectile.GetGlobalProjectile<REBDProjTag>().isREBD;
        }
    }

    public class FireDamagePlayer : ModPlayer
    {
        public float REBDBoost;
        public float FireCardDamage;
        public float FireWeaponDamage;

        public override void ResetEffects()
        {
            REBDBoost = 1f;
            FireCardDamage = 1f;
            FireWeaponDamage = 1f;
        }

        public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
        {
            // REBD
            if (item.type == ModContent.ItemType<REBD>())
            {
                damage *= REBDBoost;
            }

            // Fire-tagged cards
            if (WeaponTag.ItemTags.TryGetValue(item.type, out var tags) &&
                tags.Contains("Fire"))
            {
                damage *= FireCardDamage;
            }

            // Standard Fire Weapons
            if (FireWeaponRegistry.FireItems.Contains(item.type))
            {
                damage *= FireWeaponDamage;
            }
        }

        public override void ModifyHitNPCWithProj(
            Projectile proj,
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            // REBD
            if (proj.GetGlobalProjectile<REBDProjTag>().isREBD)
            {
                modifiers.SourceDamage *= REBDBoost;
            }

            // Fire-tagged projectiles
            if (WeaponTagProj.ProjTags.TryGetValue(proj.type, out var tags) &&
                tags.Contains("Fire"))
            {
                modifiers.SourceDamage *= FireCardDamage;
            }

            // Standard Fire Projectiles
            if (FireWeaponRegistry.FireProjectiles.Contains(proj.type))
            {
                modifiers.SourceDamage *= FireWeaponDamage;
            }
        }
    }

    public class ModdedFlameWeaponSystem : ModSystem
    {
        public override void PostSetupContent()
        {
            FireWeaponRegistry.RegisterModdedFireItem(ModContent.ItemType<FlameSwordsman>());
            FireWeaponRegistry.RegisterModdedFireItem(ModContent.ItemType<DarkfireDragon>());
            FireWeaponRegistry.RegisterModdedFireItem(ModContent.ItemType<TripleWOS>());

            FireWeaponRegistry.RegisterModdedFireProjectile(ModContent.ProjectileType<RedEyesFireball>());
            FireWeaponRegistry.RegisterModdedFireProjectile(ModContent.ProjectileType<RedEyesExplosion>());
        }
    }
}