using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles;

public class SpiritScytheHostile : ModProjectile
{
  public override string Texture =>
    "NaturiumMod/Assets/Projectiles/SpiritScytheProj";

  public override void SetDefaults()
  {
    Projectile.width = 50;
    Projectile.height = 45;

    Projectile.hostile = true;
    Projectile.penetrate = -1;
    Projectile.tileCollide = false;
    Projectile.ignoreWater = true;

    Projectile.timeLeft = 300;
    Projectile.light = 0.6f;
  }

  public override void AI()
  {
    Projectile.rotation += 0.25f;
    Projectile.velocity *= 0.99f;

    if (Main.rand.NextBool(3))
    {
      Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.Ghost);
    }
  }
}
