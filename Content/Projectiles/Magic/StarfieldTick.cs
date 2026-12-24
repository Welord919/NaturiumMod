using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Magic;

public class StarfieldTick : ModProjectile
{
  public override string Texture =>
      "NaturiumMod/Assets/Projectiles/Blank";

  public override void SetDefaults()
  {
    Projectile.width = 16;
    Projectile.height = 16;
    Projectile.friendly = true;
    Projectile.hostile = false;
    Projectile.DamageType = DamageClass.Magic;
    Projectile.timeLeft = 2;
    Projectile.penetrate = -1;
    Projectile.tileCollide = false;
  }
}