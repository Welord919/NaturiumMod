using Microsoft.Xna.Framework;


using Microsoft.Xna.Framework.Graphics;


using NaturiumMod.Content.Helpers;


using NaturiumMod.Content.Cards.Gear;


using Terraria;


using Terraria.Audio;


using Terraria.GameContent;


using Terraria.ID;


using Terraria.ModLoader;





namespace NaturiumMod.Content.Cards.LOB


{


    public class REBD : BaseCardUltra


    {


        public override string Texture =>


            "NaturiumMod/Assets/Items/Cards/LOB/rebd";





        public override string CardSubtype => "Dragon";


        public override string CardAttribute => "Dark";





        private int burstsFired = 0;





        public override void SetDefaults()


        {


            base.SetDefaults();





            Item.useStyle = ItemUseStyleID.Shoot;


            Item.consumable = false;





            Item.damage = 50;


            Item.knockBack = 3.5f;


        }





        public override bool CanUseItem(Player player)


        {


            return !player.HasBuff(


                ModContent.BuffType<SummoningSickness>()


            );


        }





        public override bool? UseItem(Player player)


        {


            player.AddBuff(


                ModContent.BuffType<SummoningSickness>(),


                180


            );





            // Preserve the original three-use card consumption.


            burstsFired++;





            if (burstsFired >= 3)


            {


                burstsFired = 0;


                ConsumeCard(player);


            }





            // Only the owning client spawns the fireballs.


            if (Main.myPlayer != player.whoAmI)


                return true;





            // Capture the cursor position when the card is used.


            Vector2 targetPosition = Main.MouseWorld;





            Vector2 initialAim =


                targetPosition - player.MountedCenter;





            if (initialAim.LengthSquared() > 1f)


            {


                player.ChangeDir(


                    initialAim.X >= 0f ? 1 : -1


                );


            }





            // Spawn just beside the player's body.


            Vector2 spawnCenter =


                player.RotatedRelativePoint(player.MountedCenter)


                + new Vector2(player.direction * 12f, -6f);





            Vector2 aimDirection =


                (targetPosition - spawnCenter).SafeNormalize(


                    new Vector2(player.direction, 0f)


                );





            const float SpreadAngle = 35f;


            const float LaunchSpeed = 5.5f;





            // 22 ticks x 5.5 speed = approximately 121 pixels.


            // This preserves the longer opening arc while making it faster.


            const float OutwardFlightTicks = 22f;





            int fireballType =


                ModContent.ProjectileType<RedEyesFireball>();





            for (int i = 0; i < 3; i++)


            {


                // Three shots: left, center, and right.


                float angle = MathHelper.ToRadians(


                    (i - 1) * SpreadAngle


                );





                Vector2 launchVelocity =


                    aimDirection.RotatedBy(angle) * LaunchSpeed;





                int projectileIndex = Projectile.NewProjectile(


                    player.GetSource_ItemUse(Item),


                    spawnCenter - new Vector2(9f, 9f),


                    launchVelocity,


                    fireballType,


                    Item.damage,


                    Item.knockBack,


                    player.whoAmI,


                    targetPosition.X,


                    targetPosition.Y,


                    OutwardFlightTicks


                );





                if (projectileIndex >= 0 &&


                    projectileIndex < Main.maxProjectiles)


                {


                    Projectile fireball =


                        Main.projectile[projectileIndex];





                    fireball.originalDamage = Item.damage;


                    fireball.netUpdate = true;


                }


            }





            return true;


        }


    }





    public class REBDTag : GlobalProjectile


    {


        public bool isREBD;





        public override bool InstancePerEntity => true;


    }





    public class RedEyesFireball : ModProjectile


    {


        public override string Texture =>


            "NaturiumMod/Assets/Items/Cards/LOB/RedEyesFireball";





        private const float HomingSpeed = 19f;


        private const float ExplosionDistance = 22f;





        public override void SetStaticDefaults()


        {


            ProjectileID.Sets.TrailCacheLength[Type] = 8;


            ProjectileID.Sets.TrailingMode[Type] = 2;


        }





        public override void SetDefaults()


        {


            Projectile.GetGlobalProjectile<REBDTag>().isREBD = true;





            // Small hitbox, matching the reduced visual size.


            Projectile.width = 18;


            Projectile.height = 18;





            Projectile.friendly = true;


            Projectile.hostile = false;


            Projectile.penetrate = -1;





            Projectile.tileCollide = false;


            Projectile.ignoreWater = true;


            Projectile.timeLeft = 180;





            Projectile.DamageType =


                ModContent.GetInstance<CardDamage>();





            Projectile.ownerHitCheck = false;


            Projectile.usesLocalNPCImmunity = true;


            Projectile.localNPCHitCooldown = -1;


        }





        public override void AI()


        {


            Vector2 targetPosition = new Vector2(


                Projectile.ai[0],


                Projectile.ai[1]


            );





            Vector2 toTarget =


                targetPosition - Projectile.Center;





            float distanceToTarget = toTarget.Length();





            // Keep the full outward arc before allowing the projectile


            // to explode or steer toward the cursor.


            //


            // This is important when the cursor is close to the player:


            // the fireballs must not explode immediately or change course


            // halfway through their intended opening fan.


            if (Projectile.ai[2] > 0f)


            {


                Projectile.ai[2]--;


            }


            else


            {


                // Stop at the target rather than orbiting it indefinitely.


                if (distanceToTarget <= ExplosionDistance)


                {


                    if (Projectile.owner == Main.myPlayer)


                    {


                        Explode();


                    }





                    return;


                }





                // Steering gets progressively stronger near the cursor.


                // This retains a broad arc at range, but tightly guides


                // the projectile during its final approach.


                float proximity = 1f - MathHelper.Clamp(


                    distanceToTarget / 180f,


                    0f,


                    1f


                );





                float steering = MathHelper.Lerp(


                    0.055f,


                    0.38f,


                    proximity


                );





                // Reduce desired velocity close to the target so the


                // fireball cannot repeatedly fly past the cursor.


                float desiredSpeed = MathHelper.Clamp(


                    distanceToTarget * 0.34f,


                    3f,


                    HomingSpeed


                );





                Vector2 desiredVelocity =


                    toTarget.SafeNormalize(Vector2.UnitX)


                    * desiredSpeed;





                // Blend the entire velocity vector toward the target.


                // Unlike rotating by a fixed angle, this also smoothly


                // adjusts speed and helps prevent tight circles.


                Projectile.velocity = Vector2.Lerp(


                    Projectile.velocity,


                    desiredVelocity,


                    steering


                );


            }





            // Make the fireball visibly spin independently of its path.


            Projectile.rotation += 0.32f;





            Lighting.AddLight(


                Projectile.Center,


                0.65f,


                0.10f,


                0.015f


            );





            // Bright embers trailing behind the projectile.


            if (Main.rand.NextBool(2))


            {


                Vector2 emberVelocity =


                    -Projectile.velocity * 0.10f;





                emberVelocity += new Vector2(


                    Main.rand.NextFloat(-1.2f, 1.2f),


                    Main.rand.NextFloat(-1.2f, 1.2f)


                );





                Dust ember = Dust.NewDustPerfect(


                    Projectile.Center,


                    Main.rand.NextBool(3)


                        ? DustID.RedTorch


                        : DustID.Torch,


                    emberVelocity,


                    100,


                    new Color(255, 65, 5),


                    Main.rand.NextFloat(0.75f, 1.2f)


                );





                ember.noGravity = true;


            }





            // Occasional dark smoke, kept subtle to avoid thick trails.


            if (Main.rand.NextBool(7))


            {


                Dust smoke = Dust.NewDustPerfect(


                    Projectile.Center,


                    DustID.Smoke,


                    -Projectile.velocity * 0.06f,


                    150,


                    new Color(120, 20, 5),


                    Main.rand.NextFloat(0.6f, 0.9f)


                );





                smoke.noGravity = true;


            }


        }





        private void Explode()


        {


            Projectile.NewProjectile(


                Projectile.GetSource_Death(),


                Projectile.Center,


                Vector2.Zero,


                ModContent.ProjectileType<RedEyesExplosion>(),


                Projectile.damage * 2,


                Projectile.knockBack,


                Projectile.owner


            );





            Projectile.Kill();


        }





        public override bool PreDraw(ref Color lightColor)


        {


            Texture2D texture =


                TextureAssets.Projectile[Type].Value;





            Texture2D pixel = TextureAssets.MagicPixel.Value;





            Vector2 origin = texture.Size() * 0.5f;





            Vector2 drawPosition =


                Projectile.Center - Main.screenPosition;





            // Scale the sprite itself to match the smaller fireball.


            float baseScale =


                Projectile.scale *


                (Projectile.width / (float)texture.Width);





            float pulse =


                1f + 0.045f *


                (float)System.Math.Sin(


                    Main.GlobalTimeWrappedHourly * 14f


                );





            // -----------------------------------------------------


            // 1. Slim afterimage trail.


            // -----------------------------------------------------


            for (int i = Projectile.oldPos.Length - 1; i >= 0; i--)


            {


                Vector2 oldPosition = Projectile.oldPos[i];





                if (oldPosition == Vector2.Zero)


                    continue;





                float fade =


                    1f - i / (float)Projectile.oldPos.Length;





                Vector2 trailPosition =


                    oldPosition


                    + new Vector2(


                        Projectile.width * 0.5f,


                        Projectile.height * 0.5f


                    )


                    - Main.screenPosition;





                Main.EntitySpriteDraw(


                    texture,


                    trailPosition,


                    null,


                    new Color(255, 45, 0, 150) * (fade * 0.30f),


                    Projectile.rotation - i * 0.06f,


                    origin,


                    baseScale * (0.65f + fade * 0.25f),


                    SpriteEffects.None,


                    0


                );


            }





            // -----------------------------------------------------


            // 2. Tight crimson outer glow.


            // -----------------------------------------------------


            Main.EntitySpriteDraw(


                texture,


                drawPosition,


                null,


                new Color(255, 20, 0, 85),


                Projectile.rotation,


                origin,


                baseScale * 1.18f * pulse,


                SpriteEffects.None,


                0


            );





            // -----------------------------------------------------


            // 3. Orange inner glow.


            // -----------------------------------------------------


            Main.EntitySpriteDraw(


                texture,


                drawPosition,


                null,


                new Color(255, 85, 5, 110),


                Projectile.rotation - 0.12f,


                origin,


                baseScale * 1.04f * pulse,


                SpriteEffects.None,


                0


            );





            // -----------------------------------------------------


            // 4. Three orbiting fire streaks make the spin visible.


            // -----------------------------------------------------


            float spinAngle = Projectile.rotation * 1.65f;





            for (int i = 0; i < 3; i++)


            {


                float orbitAngle =


                    spinAngle + MathHelper.TwoPi * i / 3f;





                Vector2 offset = new Vector2(


                    (float)System.Math.Cos(orbitAngle),


                    (float)System.Math.Sin(orbitAngle)


                ) * 5.5f;





                Vector2 streakPosition =


                    drawPosition + offset;





                float streakAngle = orbitAngle + 0.7f;





                float streakLength;





                if (i == 0)


                    streakLength = 8f;


                else if (i == 1)


                    streakLength = 6f;


                else


                    streakLength = 4f;





                DrawFlameStreak(


                    pixel,


                    streakPosition,


                    streakAngle,


                    streakLength,


                    3.0f,


                    new Color(255, 25, 0, 100)


                );





                DrawFlameStreak(


                    pixel,


                    streakPosition,


                    streakAngle,


                    streakLength * 0.75f,


                    1.5f,


                    new Color(255, 145, 25, 235)


                );


            }





            // -----------------------------------------------------


            // 5. Main fireball sprite.


            // -----------------------------------------------------


            Main.EntitySpriteDraw(


                texture,


                drawPosition,


                null,


                lightColor,


                Projectile.rotation,


                origin,


                baseScale,


                SpriteEffects.None,


                0


            );





            return false;


        }





        private static void DrawFlameStreak(


            Texture2D pixel,


            Vector2 position,


            float rotation,


            float length,


            float thickness,


            Color color)


        {


            Main.EntitySpriteDraw(


                pixel,


                position,


                new Rectangle(0, 0, 1, 1),


                color,


                rotation,


                new Vector2(0f, 0.5f),


                new Vector2(length, thickness),


                SpriteEffects.None,


                0


            );


        }


    }





    public class RedEyesExplosion : ModProjectile


    {


        public override string Texture =>


            "Terraria/Images/Projectile_"


            + ProjectileID.InfernoFriendlyBlast;





        public override void SetDefaults()


        {


            Projectile.GetGlobalProjectile<REBDTag>().isREBD = true;





            Projectile.width = 80;


            Projectile.height = 80;





            Projectile.friendly = true;


            Projectile.hostile = false;


            Projectile.penetrate = -1;





            Projectile.timeLeft = 2;


            Projectile.tileCollide = false;


            Projectile.ignoreWater = true;





            // Preserve the original explosion damage class.


            Projectile.DamageType = DamageClass.Ranged;





            Projectile.ownerHitCheck = false;


            Projectile.usesLocalNPCImmunity = true;


            Projectile.localNPCHitCooldown = -1;


        }





        public override void AI()


        {


            // Run the explosion effects once.


            if (Projectile.localAI[0] != 0f)


                return;





            Projectile.localAI[0] = 1f;





            SoundEngine.PlaySound(


                SoundID.Item14,


                Projectile.Center


            );





            Lighting.AddLight(


                Projectile.Center,


                1.0f,


                0.18f,


                0.025f


            );





            // Dust effects are cosmetic and do not need to run on


            // the dedicated server.


            if (Main.netMode == NetmodeID.Server)


                return;





            // -----------------------------------------------------


            // 1. Large ring of crimson fire.


            // -----------------------------------------------------


            const int FlameCount = 36;





            for (int i = 0; i < FlameCount; i++)


            {


                float angle =


                    MathHelper.TwoPi * i / FlameCount


                    + Main.rand.NextFloat(-0.06f, 0.06f);





                float speed = Main.rand.NextFloat(3.5f, 8.5f);





                Vector2 velocity =


                    Vector2.UnitX.RotatedBy(angle) * speed;





                Dust flame = Dust.NewDustPerfect(


                    Projectile.Center,


                    Main.rand.NextBool(3)


                        ? DustID.RedTorch


                        : DustID.Torch,


                    velocity,


                    70,


                    new Color(255, 45, 5),


                    Main.rand.NextFloat(1.4f, 2.2f)


                );





                flame.noGravity = true;


            }





            // -----------------------------------------------------


            // 2. Bright, fast-moving sparks.


            // -----------------------------------------------------


            const int SparkCount = 20;





            for (int i = 0; i < SparkCount; i++)


            {


                float angle =


                    Main.rand.NextFloat(MathHelper.TwoPi);





                float speed = Main.rand.NextFloat(5f, 10f);





                Vector2 velocity =


                    Vector2.UnitX.RotatedBy(angle) * speed;





                Dust spark = Dust.NewDustPerfect(


                    Projectile.Center,


                    DustID.Torch,


                    velocity,


                    0,


                    new Color(255, 175, 40),


                    Main.rand.NextFloat(0.8f, 1.4f)


                );





                spark.noGravity = true;


            }





            // -----------------------------------------------------


            // 3. Dark smoke surrounding the hot center.


            // -----------------------------------------------------


            for (int i = 0; i < 12; i++)


            {


                Vector2 offset = new Vector2(


                    Main.rand.NextFloat(-12f, 12f),


                    Main.rand.NextFloat(-12f, 12f)


                );





                Vector2 velocity = new Vector2(


                    Main.rand.NextFloat(-2f, 2f),


                    Main.rand.NextFloat(-3f, 0f)


                );





                Dust smoke = Dust.NewDustPerfect(


                    Projectile.Center + offset,


                    DustID.Smoke,


                    velocity,


                    100,


                    new Color(100, 20, 15),


                    Main.rand.NextFloat(1.0f, 1.6f)


                );





                smoke.noGravity = false;


            }


        }


    }


}