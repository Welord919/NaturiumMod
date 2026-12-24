using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NaturiumMod.Content.StatusEffects;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Ranged;

public class DecayFog : ModProjectile
{
    private int _DamageTimer = 0;
    public override string Texture =>
        $"Terraria/Images/Gore_{GoreID.Smoke2}";

    public override void SetDefaults()
    {
        Projectile.width = 80;
        Projectile.height = 80;
        Projectile.friendly = true;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 240; // 4 seconds
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;

        Projectile.alpha = 0; // start fully visible
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Texture2D texture = TextureAssets.Projectile[Projectile.type].Value;

        Vector2 drawPos = Projectile.Center - Main.screenPosition;
        Vector2 origin = texture.Size() / 2f;

        float scale = 2.2f; // scale up the fog

        // Purple tint
        Color fogColor = new Color(180, 0, 255) * (1f - Projectile.alpha / 255f);

        Main.EntitySpriteDraw(
            texture,
            drawPos,
            null,
            fogColor,
            Projectile.rotation,
            origin,
            scale,
            SpriteEffects.None,
            0
        );

        return false; // we handled drawing
    }

    public override void AI()
    {
        // Fade out over time (your old working fade)
        Projectile.alpha = (int)MathHelper.Lerp(0, 255, 1f - Projectile.timeLeft / 240f);

        // Fog dust
        if (Main.rand.NextBool(3))
        {
            int dust = Dust.NewDust(
                Projectile.position,
                Projectile.width,
                Projectile.height,
                DustID.Poisoned,
                Main.rand.NextFloat(-1, 1),
                Main.rand.NextFloat(-1, 1),
                150,
                new Color(180, 0, 255),
                1.2f
            );
            Main.dust[dust].noGravity = true;
        }

        // Damage timer for 5 DPS
        _DamageTimer++;
        foreach (NPC npc in Main.npc)
        {
            if (!npc.active || npc.friendly || npc.Distance(Projectile.Center) >= 60f)
            {
                continue;
            }

            // Apply debuff
            npc.AddBuff(ModContent.BuffType<DecayEffect>(), 60);

            if (_DamageTimer < 12)
            {
                continue;
            }

            // 5 DPS = 1 damage every 12 ticks
            npc.StrikeNPC(new NPC.HitInfo()
            {
                Damage = 1,
                Knockback = 0f,
                HitDirection = 0,
                Crit = false
            });
        }

        if (_DamageTimer >= 12)
        {
            _DamageTimer = 0;
        }
    }
}
