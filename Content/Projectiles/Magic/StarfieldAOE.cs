using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Magic;

public class StarfieldAoE : ModProjectile
{
  private int _TickTimer;
  public override string Texture =>
      "NaturiumMod/Assets/Projectiles/StarfieldAoE";

  public override void SetDefaults()
  {
    Main.projFrames[Projectile.type] = 4;
    Projectile.width = 50;
    Projectile.height = 50;
    Projectile.friendly = true;
    Projectile.hostile = false;
    Projectile.DamageType = DamageClass.Magic;
    Projectile.penetrate = -1;
    Projectile.timeLeft = 160;
    Projectile.tileCollide = false;
    Projectile.alpha = 0;
  }

  public override void OnSpawn(IEntitySource source)
  {
    Projectile.frame = Main.rand.Next(Main.projFrames[Projectile.type]);
    Projectile.frameCounter = Main.rand.Next(0, 4);
  }

  public override void AI()
  {
    Projectile.frameCounter++;
    if (Projectile.frameCounter >= 4)
    {
      Projectile.frameCounter = 0;
      Projectile.frame++;
      if (Projectile.frame >= Main.projFrames[Projectile.type])
      {
        Projectile.frame = 0;
      }
    }

    if (Main.rand.NextBool(6))
    {
      Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.GemSapphire);
    }

    _TickTimer++;
    if (_TickTimer >= 12)
    {
      _TickTimer = 0;
      if (Main.myPlayer == Projectile.owner)
      {
        Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero,
            ModContent.ProjectileType<StarfieldTick>(), Projectile.damage, 0f, Projectile.owner);
      }
    }

    Projectile.localAI[0]++;
    int fadeDuration = 120;
    float progress = Projectile.localAI[0] / fadeDuration;
    progress = MathHelper.Clamp(progress, 0f, 1f);
    Projectile.alpha = (int)(progress * 255f);

    if (progress >= 1f)
    {
      Projectile.Kill();
    }
  }
}