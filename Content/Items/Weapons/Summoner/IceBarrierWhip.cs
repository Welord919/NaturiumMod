using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NaturiumMod.Content.Items.Materials;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Summoner
{
    public class IceBarrierWhip : ModItem
    {
        public override string Texture => "NaturiumMod/Assets/Items/IceBarrier/IceBarrierWhip";
        public override void SetDefaults()
        {
            Item.width = 40;
            Item.height = 40;

            // Whip setup
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 35;
            Item.useTime = 35;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = false;

            // Hybrid damage
            Item.DamageType = DamageClass.MagicSummonHybrid;
            Item.damage = 20;
            Item.knockBack = 2f;

            // Magic scaling baked in
            Item.GetGlobalItem<IceBarrierWhipGlobal>().magicScaling = 0.20f;

            Item.shoot = ModContent.ProjectileType<IceBarrierWhipProj>();
            Item.shootSpeed = 1f;

            Item.rare = ItemRarityID.Blue;
            Item.value = Item.buyPrice(gold: 1);
        }
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<IceBarrierCore>(), 15)
                .AddIngredient(ItemID.FrostburnArrow, 25)
                .AddIngredient(ItemID.Sapphire, 8)
                .AddTile(TileID.Anvils)
                .Register();
        }

    }

    // Adds magic scaling to a summon weapon
    public class IceBarrierWhipGlobal : GlobalItem
    {
        public float magicScaling;

        public override bool InstancePerEntity => true;

        public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
        {
            if (magicScaling > 0f)
            {
                damage += player.GetDamage(DamageClass.Magic).Additive * magicScaling;
            }
        }
    }

    public class IceBarrierWhipProj : ModProjectile
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/IceBarrier/IceBarrierWhipProj";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.IsAWhip[Type] = true;
        }

        public override void SetDefaults()
        {
            Projectile.DefaultToWhip();

            Projectile.WhipSettings.Segments = 10;
            Projectile.WhipSettings.RangeMultiplier = 6f;
        }

        public override void OnHitNPC(
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            target.AddBuff(BuffID.Frostburn, 180);

            // Ice shard burst.
            for (int i = 0; i < 4; i++)
            {
                Vector2 velocity =
                    Main.rand.NextVector2Circular(3f, 3f);

                Dust.NewDustPerfect(
                    target.Center,
                    DustID.IceTorch,
                    velocity,
                    150,
                    Color.Cyan,
                    1.2f
                );
            }
        }
        private void DrawRedLine(List<Vector2> points)
        {
            Texture2D pixel = TextureAssets.MagicPixel.Value;

            Rectangle source = new Rectangle(0, 0, 1, 1);
            Vector2 origin = new Vector2(0.5f, 0.5f);

            for (int i = 0; i < points.Count - 1; i++)
            {
                Vector2 start = points[i];
                Vector2 end = points[i + 1];

                Vector2 difference = end - start;

                float length = difference.Length();

                if (length <= 0.01f)
                    continue;

                float rotation =
                    difference.ToRotation() - MathHelper.PiOver2;

                Color color = Lighting.GetColor(
                    start.ToTileCoordinates(),
                    new Color(220, 35, 45)
                );

                Main.EntitySpriteDraw(
                    pixel,
                    (start + end) * 0.5f - Main.screenPosition,
                    source,
                    color,
                    rotation,
                    origin,
                    new Vector2(2.5f, length),
                    SpriteEffects.None,
                    0
                );
            }
        }
        public override bool PreDraw(ref Color lightColor)
        {
            List<Vector2> points = new List<Vector2>();

            Projectile.FillWhipControlPoints(
                Projectile,
                points
            );

            if (points.Count < 2)
                return false;
            DrawRedLine(points);
            Main.instance.LoadProjectile(Type);

            Texture2D texture = TextureAssets.Projectile[Type].Value;

            SpriteEffects flip =
                Projectile.spriteDirection < 0
                    ? SpriteEffects.None
                    : SpriteEffects.FlipHorizontally;

            // Your texture has the tip at the top and handle at the bottom.
            // Flip the individual regions so the whip draws outward from the hand.
            flip |= SpriteEffects.FlipVertically;

            const int textureWidth = 14;

            Vector2 position = points[0];

            // --------------------------------------------------
            // HANDLE
            // --------------------------------------------------

            Rectangle handleFrame = new Rectangle(
                0,
                102,
                textureWidth,
                22
            );

            Vector2 handleOrigin = new Vector2(
                7f,
                10f
            );

            Vector2 handleDirection =
                points[1] - points[0];

            float handleRotation =
                handleDirection.ToRotation() - MathHelper.PiOver2;

            Color handleColor = Lighting.GetColor(
                points[0].ToTileCoordinates()
            );

            Main.EntitySpriteDraw(
                texture,
                position - Main.screenPosition,
                handleFrame,
                handleColor,
                handleRotation,
                handleOrigin,
                1f,
                flip,
                0
            );

            // --------------------------------------------------
            // THREE WHIP SECTIONS
            // --------------------------------------------------

            int chainCount = points.Count - 2;

            for (int i = 1; i < points.Count - 1; i++)
            {
                int chainIndex = i - 1;

                float progress =
                    (chainIndex + 0.5f) / chainCount;

                Rectangle frame;

                // Closest to the handle.
                if (progress < 1f / 3f)
                {
                    frame = new Rectangle(
                        0, 76, textureWidth, 26
                    );
                }
                // Middle section.
                else if (progress < 2f / 3f)
                {
                    frame = new Rectangle(
                        0, 50, textureWidth, 26
                    );
                }
                // Closest to the tip.
                else
                {
                    frame = new Rectangle(
                        0, 24, textureWidth, 26
                    );
                }

                Vector2 element = points[i];

                Vector2 diff =
                    points[i + 1] - points[i];

                float rotation =
                    diff.ToRotation() - MathHelper.PiOver2;

                Color color = Lighting.GetColor(
                    element.ToTileCoordinates()
                );

                // The red joint is centered approximately 13 pixels
                // into each 26-pixel section.
                Vector2 origin = new Vector2(
                    7f,
                    13f
                );

                Main.EntitySpriteDraw(
                    texture,
                    element - Main.screenPosition,
                    frame,
                    color,
                    rotation,
                    origin,
                    1f,
                    flip,
                    0
                );
            }

            // --------------------------------------------------
            // ICE TIP
            // --------------------------------------------------

            int last = points.Count - 1;

            Rectangle tipFrame = new Rectangle(
                0,
                0,
                textureWidth,
                24
            );

            Vector2 tipOrigin = new Vector2(
                7f,
                23f
            );

            Vector2 tipDirection =
                points[last] - points[last - 1];

            float tipRotation =
                tipDirection.ToRotation() - MathHelper.PiOver2;

            Color tipColor = Lighting.GetColor(
                points[last].ToTileCoordinates()
            );

            Main.EntitySpriteDraw(
                texture,
                points[last] - Main.screenPosition,
                tipFrame,
                tipColor,
                tipRotation,
                tipOrigin,
                1f,
                flip,
                0
            );

            return false;
        }
    }
}