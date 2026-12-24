using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Magic;

public class TheiaSpiral : ModProjectile
{
    private const int Duration = 90;
    private const float MaximumRadius = 900f;
    private readonly bool[] _DamagedNPCs = new bool[Main.maxNPCs];

    // This projectile is drawn entirely in PreDraw. Use an existing placeholder
    // texture so loading the projectile does not depend on a missing asset.
    public override string Texture =>
        "NaturiumMod/Assets/Projectiles/Blank";

    public override void SetDefaults()
    {
        Projectile.width = 2;
        Projectile.height = 2;
        // Damage is applied manually in AI; avoid Terraria's projectile hitbox removing it on contact.
        Projectile.friendly = false;
        Projectile.DamageType = DamageClass.Magic;
        Projectile.timeLeft = Duration;
        Projectile.tileCollide = false;
        // Keep the projectile in the draw pass so PreDraw can render the spiral.
        Projectile.hide = false;
    }

    public override void AI()
    {
        if (Projectile.owner < 0 || Projectile.owner >= Main.player.Length)
        {
            Projectile.Kill();
            return;
        }

        Player owner = Main.player[Projectile.owner];
        if (!owner.active)
        {
            Projectile.Kill();
            return;
        }

        Projectile.Center = owner.Center;

        if (Main.netMode != NetmodeID.Server && Main.GameUpdateCount % 3 == 0)
        {
            float dustProgress = 1f - Projectile.timeLeft / (float)Duration;
            float dustRadius = MathHelper.Lerp(40f, MaximumRadius, dustProgress);
            float rotation = dustProgress * MathHelper.TwoPi;

            for (int spiral = 0; spiral < 4; spiral++)
            {
                float spiralOffset = spiral * MathHelper.TwoPi / 4f;
                float amount = (dustProgress + spiral * 0.25f) % 1f;
                float angle = amount * (MathHelper.Pi * 6f) + rotation + spiralOffset;
                Vector2 dustPosition = owner.Center + angle.ToRotationVector2() * (dustRadius * amount);
                Vector2 dustVelocity = (owner.Center - dustPosition) * 0.018f;
                Dust dust = Dust.NewDustPerfect(dustPosition, DustID.BlueTorch, dustVelocity, 100, Color.DeepSkyBlue, 1.15f);
                dust.noGravity = true;
            }
        }

        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            return;
        }
        
        float progress = 1f - Projectile.timeLeft / (float)Duration;
        float radius = MathHelper.Lerp(40f, MaximumRadius, progress);
        foreach (NPC npc in Main.npc)
        {
            if (npc.whoAmI < 0 ||
                npc.whoAmI >= _DamagedNPCs.Length ||
                _DamagedNPCs[npc.whoAmI] ||
                !npc.active ||
                npc.lifeMax <= 0 ||
                npc.lifeMax >= 250 ||
                Vector2.Distance(owner.Center, npc.Center) > radius)
            {
                continue;
            }

            _DamagedNPCs[npc.whoAmI] = true;
            int hitDirection = npc.Center.X >= owner.Center.X ? 1 : -1;
            npc.SimpleStrikeNPC(Projectile.damage, hitDirection);
        }
    }

    public override bool PreDraw(ref Color lightColor)
    {
        if (Projectile.owner < 0 || Projectile.owner >= Main.player.Length)
        {
            return false;
        }

        Player owner = Main.player[Projectile.owner];
        if (!owner.active)
        {
            return false;
        }

        float progress = 1f - Projectile.timeLeft / (float)Duration;
        float radius = MathHelper.Lerp(40f, MaximumRadius, progress);
        Texture2D pixel = TextureAssets.MagicPixel.Value;
        const int spiralCount = 4;
        const int pointCount = 100;
        const float totalAngle = MathHelper.Pi * 6f;

        for (int spiral = 0; spiral < spiralCount; spiral++)
        {
            Vector2 previous = owner.Center;
            float spiralOffset = spiral * MathHelper.TwoPi / spiralCount;

            for (int i = 1; i < pointCount; i++)
            {
                float amount = i / (float)(pointCount - 1);
                float angle = amount * totalAngle + progress * MathHelper.TwoPi + spiralOffset;
                Vector2 point = owner.Center + angle.ToRotationVector2() * (radius * amount);
                Vector2 difference = point - previous;
                float lineRotation = difference.ToRotation();
                float opacity = (1f - amount) * 0.55f + 0.25f;
                Color color = Color.Lerp(Color.DeepSkyBlue, Color.White, 1f - amount) * opacity;

                Main.EntitySpriteDraw(
                    pixel,
                    previous - Main.screenPosition,
                    new Rectangle(0, 0, 1, 1),
                    color,
                    lineRotation,
                    Vector2.Zero,
                    new Vector2(difference.Length(), 2.5f),
                    SpriteEffects.None,
                    0
                );

                previous = point;
            }
        }

        return false;
    }
}
