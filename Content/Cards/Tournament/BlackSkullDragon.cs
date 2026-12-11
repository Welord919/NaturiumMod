


using Microsoft.Xna.Framework;


using Microsoft.Xna.Framework.Graphics;


using NaturiumMod.Content.Helpers;


using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;


using NaturiumMod.Content.Cards.LOB;




using System;


using System.Collections.Generic;


using Terraria;


using Terraria.DataStructures;


using Terraria.GameContent;


using Terraria.ID;


using Terraria.ModLoader;





namespace NaturiumMod.Content.Cards.Tournament


{


    public class BlackSkullDragon : BaseCardFusion


    {


        public override string Texture =>


            "NaturiumMod/Assets/Items/Cards/TournamentPacks/BlackSkullDragon";





        public override string CardSubtype => "Dragon";


        public override IEnumerable<string> CardAttributes => new[] { "Dark", "Fire" };


        private const int UsesPerCard = 10;


        private const float AutoStrikeRangeTiles = 40f;





        private int usesLeft = UsesPerCard;





        public override void SetDefaults()


        {


            base.SetDefaults();





            Item.consumable = false;


            Item.useStyle = ItemUseStyleID.Shoot;


            Item.useTime = 25;


            Item.useAnimation = 25;


            Item.damage = 150;


            Item.knockBack = 5f;


            Item.noMelee = true;


            Item.shootSpeed = 0f;


            Item.UseSound = SoundID.Item8;


            Item.shoot = ModContent.ProjectileType<ArchfiendLightning>();


        }


        public override void AddRecipes()


        {


            CreateRecipe()


                .AddIngredient(ModContent.ItemType<DragonScale>(), 10)


                .AddIngredient(ModContent.ItemType<REBD>(), 1)


                .AddIngredient(ModContent.ItemType<SummonedSkull>(), 1)


                .AddIngredient(ModContent.ItemType<DarkEssence>(), 8)


                .AddIngredient(ModContent.ItemType<FireEssence>(), 8)


                .AddIngredient(ModContent.ItemType<Polymerization>(), 1)


                .AddTile(ModContent.TileType<FusionAltarTile>())


                .Register();


        }





        public override bool CanUseItem(Player player)


        {


            return usesLeft > 0 &&


                !player.HasBuff(ModContent.BuffType<SummoningSickness>());


        }


        public override bool? UseItem(Player player)


        {


            usesLeft--;





            player.AddBuff(


                ModContent.BuffType<SummoningSickness>(),


                25


            );





            ArchfiendAttackHelper.FireBlackSkullDragon(


                this,


                player,


                ModContent.GetInstance<CardDamage>()


            );





            if (usesLeft <= 0)


            {


                ConsumeCardManually(player);


                usesLeft = UsesPerCard;


            }





            return true;


        }


        // Prevent the standard Shoot hook from creating an extra projectile.


        public override bool Shoot(


            Player player,


            EntitySource_ItemUse_WithAmmo source,


            Vector2 position,


            Vector2 velocity,


            int type,


            int damage,


            float knockback)


        {


            return false;


        }





    }





    public class BlackSkullDragonFireBurst : ModProjectile


    {


        public override string Texture =>


            "NaturiumMod/Assets/Projectiles/LightDisc";





        private bool HasMaxArchfiendStacks


        {


            get


            {


                if (Projectile.owner < 0 ||


                    Projectile.owner >= Main.maxPlayers)


                {


                    return false;


                }





                Player owner = Main.player[Projectile.owner];





                return owner.active &&


                    owner.GetModPlayer<ArchfiendPlayer>()


                        .HasMaxArchfiendStacks;


            }


        }





        public override void SetDefaults()


        {


            Projectile.width = 18;


            Projectile.height = 18;





            Projectile.friendly = true;


            Projectile.hostile = false;


            Projectile.tileCollide = false;


            Projectile.ignoreWater = true;





            Projectile.timeLeft = 24;


            Projectile.penetrate = 2;





            Projectile.DamageType =


                ModContent.GetInstance<CardDamage>();





            Projectile.usesLocalNPCImmunity = true;


            Projectile.localNPCHitCooldown = 8;


        }





        public override void AI()


        {


            Projectile.rotation = Projectile.velocity.ToRotation();





            bool empowered = HasMaxArchfiendStacks;





            if (empowered)


            {


                Lighting.AddLight(


                    Projectile.Center,


                    0.35f,


                    0.015f,


                    0.035f


                );


            }


            else


            {


                Lighting.AddLight(


                    Projectile.Center,


                    0.8f,


                    0.08f,


                    0.015f


                );


            }





            // Leave sparks and flames behind the moving wave.


            if (Projectile.timeLeft % 2 == 0)


            {


                Vector2 backward =


                    -Projectile.velocity.SafeNormalize(Vector2.UnitX);





                Dust dust = Dust.NewDustPerfect(


                    Projectile.Center,


                    DustID.Torch,


                    backward * Main.rand.NextFloat(1f, 3f),


                    100,


                    empowered


                        ? new Color(130, 0, 20)


                        : new Color(255, 65, 5),


                    Main.rand.NextFloat(1.1f, 1.7f)


                );





                dust.noGravity = true;


            }


        }





        public override void OnHitNPC(


            NPC target,


            NPC.HitInfo hit,


            int damageDone)


        {


            if (Projectile.owner < 0 ||


                Projectile.owner >= Main.maxPlayers)


            {


                return;


            }





            Player owner = Main.player[Projectile.owner];





            if (!owner.active)


                return;





            ArchfiendPlayer archfiend =


                owner.GetModPlayer<ArchfiendPlayer>();





            // Preserve the Archfiend kill-stack effect for fire-wave kills.


            if (target.life <= 0 &&


                archfiend.ArchfiendStacks <


                    ArchfiendPlayer.MaxArchfiendStacks &&


                Main.rand.NextFloat() < 0.25f)


            {


                archfiend.TryAddArchfiendStack();


            }





            // Preserve the tier-five Confused chance.


            if (archfiend.HasMaxArchfiendStacks &&


                Main.rand.NextFloat() < 0.25f)


            {


                target.AddBuff(BuffID.Confused, 180);


            }





            // Intentionally no SpawnFireBlast call here.


            // This projectile cannot chain into another radial blast.


        }





        public override bool PreDraw(ref Color lightColor)


        {


            // Draw the actual LightDisc texture. Drawing MagicPixel here was


            // the reason this projectile looked like a solid rectangle.


            Texture2D disc = ModContent.Request<Texture2D>(


                "NaturiumMod/Assets/Projectiles/LightDisc"


            ).Value;





            Vector2 center =


                Projectile.Center - Main.screenPosition;





            Vector2 direction =


                Projectile.velocity.SafeNormalize(Vector2.UnitX);





            float rotation = direction.ToRotation();


            Vector2 origin = disc.Size() * 0.5f;


            bool empowered = HasMaxArchfiendStacks;





            Color outerColor = empowered


                ? new Color(95, 0, 18, 255)


                : new Color(255, 25, 0, 255);





            Color middleColor = empowered


                ? new Color(145, 0, 24, 255)


                : new Color(255, 70, 5, 255);





            Color coreColor = empowered


                ? new Color(210, 25, 45, 255)


                : new Color(255, 175, 65, 255);





            // A short textured afterimage gives the fast-moving disc a flame trail.


            // Every layer uses LightDisc rather than drawing a rectangular pixel.


            for (int i = 3; i >= 1; i--)


            {


                Vector2 trailPosition = center - direction * (i * 6f);


                float fade = 1f - i * 0.22f;





                Main.EntitySpriteDraw(


                    disc,


                    trailPosition,


                    null,


                    outerColor * (0.48f * fade),


                    rotation,


                    origin,


                    1.35f + i * 0.08f,


                    SpriteEffects.None,


                    0


                );


            }





            // Layered copies add a bright fiery center while retaining the PNG's shape.


            Main.EntitySpriteDraw(


                disc,


                center,


                null,


                outerColor * 0.70f,


                rotation,


                origin,


                1.55f,


                SpriteEffects.None,


                0


            );





            Main.EntitySpriteDraw(


                disc,


                center,


                null,


                middleColor * 0.90f,


                rotation,


                origin,


                1.10f,


                SpriteEffects.None,


                0


            );





            Main.EntitySpriteDraw(


                disc,


                center,


                null,


                coreColor,


                rotation,


                origin,


                0.70f,


                SpriteEffects.None,


                0


            );





            return false;


        }





        public override bool? CanCutTiles() => false;


    }


}


