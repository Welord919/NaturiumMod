using NaturiumMod.Content.Items.Weapons.Magic;
using NaturiumMod.Content.Items.Weapons.Summoner;
using NaturiumMod.Content.Projectiles;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Helpers
{
    public static class IceWeaponRegistry
    {
        public static readonly HashSet<int> IceItems = new()
        {
            ItemID.IceBlade,
            ItemID.Frostbrand,
            ItemID.IceBoomerang,
            ItemID.FrostStaff,
            ItemID.FlowerofFrost,
            ItemID.FrostDaggerfish,
            ItemID.IceBow,
            ItemID.IceSickle,
            ItemID.StaffoftheFrostHydra,
            ItemID.SnowballCannon,
            ItemID.SnowballLauncher,
            ItemID.WandofFrosting,
            ItemID.FrostHelmet,
            ItemID.FrostBreastplate,
            ItemID.FrostLeggings,
        };

        public static readonly HashSet<int> IceProjectiles = new()
        {
            ProjectileID.IceBolt,
            ProjectileID.FrostBoltSword,
            ProjectileID.FrostBlastFriendly,
            ProjectileID.FrostDaggerfish,
            ProjectileID.FrostArrow,
            ProjectileID.FrostBeam,
            ProjectileID.IceSickle,
            ProjectileID.FrostHydra,
            ProjectileID.IceSpike,
            ProjectileID.SnowBallFriendly,
            ProjectileID.WandOfFrostingFrost,
        };

        public static void RegisterModdedIceItem(int itemType)
        {
            IceItems.Add(itemType);
        }

        public static void RegisterModdedIceProjectile(int projType)
        {
            IceProjectiles.Add(projType);
        }

        public static bool IsIceItem(Item item)
        {
            if (IceItems.Contains(item.type))
                return true;

            return WeaponTag.ItemTags.TryGetValue(item.type, out var tags) &&
                   tags.Contains("Ice");
        }

        public static bool IsIceProjectile(Projectile projectile)
        {
            if (IceProjectiles.Contains(projectile.type))
                return true;

            return WeaponTagProj.ProjTags.TryGetValue(projectile.type, out var tags) &&
                   tags.Contains("Ice");
        }
    }

    public class IceDamagePlayer : ModPlayer
    {
        public float IceWeaponDamage;
        public float IceCardDamage;

        public override void ResetEffects()
        {
            IceWeaponDamage = 1f;
            IceCardDamage = 1f;
        }

        public override void ModifyWeaponDamage(
            Item item,
            ref StatModifier damage)
        {
            if (IceWeaponRegistry.IsIceItem(item))
            {
                damage *= IceWeaponDamage;
            }

            if (IsIceCard(item))
            {
                damage *= IceCardDamage;
            }
        }

        public override void ModifyHitNPCWithProj(
            Projectile proj,
            NPC target,
            ref NPC.HitModifiers modifiers)
        {
            if (IceWeaponRegistry.IsIceProjectile(proj))
            {
                modifiers.SourceDamage *= IceWeaponDamage;
            }

            if (IsIceCardProjectile(proj))
            {
                modifiers.SourceDamage *= IceCardDamage;
            }
        }

        private static bool IsIceCard(Item item)
        {
            return item.DamageType == ModContent.GetInstance<CardDamage>() &&
                   WeaponTag.ItemTags.TryGetValue(item.type, out var tags) &&
                   tags.Contains("Ice");
        }

        private static bool IsIceCardProjectile(Projectile projectile)
        {
            return projectile.DamageType == ModContent.GetInstance<CardDamage>() &&
                   WeaponTagProj.ProjTags.TryGetValue(projectile.type, out var tags) &&
                   tags.Contains("Ice");
        }
    }

    public class ModdedIceWeaponSystem : ModSystem
    {
        public override void PostSetupContent()
        {
            IceWeaponRegistry.RegisterModdedIceItem(
                ModContent.ItemType<TrishulaWeapon>());

            IceWeaponRegistry.RegisterModdedIceProjectile(
                ModContent.ProjectileType<TrishulaProj>());

            IceWeaponRegistry.RegisterModdedIceItem(
                ModContent.ItemType<TrishulaZeroWeapon>());

            IceWeaponRegistry.RegisterModdedIceProjectile(
                ModContent.ProjectileType<TrishulaZeroProj>());

            IceWeaponRegistry.RegisterModdedIceItem(
                ModContent.ItemType<IceBarrierWhip>());

            IceWeaponRegistry.RegisterModdedIceProjectile(
                ModContent.ProjectileType<IceBarrierWhipProjectile>());

            IceWeaponRegistry.RegisterModdedIceItem(
                ModContent.ItemType<TripleWOF>());
        }
    }
}