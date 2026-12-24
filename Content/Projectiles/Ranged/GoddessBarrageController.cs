using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Ranged;

public class GoddessBarrageController : ModProjectile
{
    private int _Timer = 0;
    private int _ShotsFired = 0;
    public override string Texture =>
        "NaturiumMod/Assets/Projectiles/GoddessArrowProj";

    public override void SetDefaults()
    {
        Projectile.width = 2;
        Projectile.height = 2;
        Projectile.friendly = false;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 60; // lasts long enough for 3 shots
        Projectile.tileCollide = false;
        Projectile.hide = true;
    }

    public override void AI()
    {
        _Timer++;

        if (_Timer < 9)
        {
            return;
        }

        // Fire every 9 ticks (~0.15 seconds)
        _Timer = 0;
        _ShotsFired++;

        Player player = Main.player[Projectile.owner];

        Vector2 velocity = Projectile.velocity;

        // Fire a Goddess Arrow
        Projectile.NewProjectile(
            Projectile.GetSource_FromThis(),
            player.Center,
            velocity,
            ModContent.ProjectileType<GoddessArrowProj>(),
            (int)(Projectile.damage * 0.5f),
            2f,
            player.whoAmI
        );

        if (_ShotsFired >= 3)
        {
            Projectile.Kill();
        }
    }
}
