using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Helpers;

public class FabledBladePlayer : ModPlayer
{
  public float EffectPercentage { get; set;} = 0f; // 0% → 10% or 15%
  public bool UsingAndwraith { get; set;} = false;
  public bool UsingLeviathan { get; set;} = false;

  public override void ResetEffects()
  {
    UsingAndwraith = false;
    UsingLeviathan = false;
  }

  public override void OnHitByNPC(NPC npc, Player.HurtInfo hurtInfo)
  {
    EffectPercentage = 0f;
  }

  public override void OnHitByProjectile(Projectile proj, Player.HurtInfo hurtInfo)
  {
    EffectPercentage = 0f;
  }

  public override void PostUpdate()
  {
    if (EffectPercentage <= 0f)
    {
      return;
    }

    Player.GetDamage(DamageClass.Melee) += EffectPercentage;
    float lightStrength = 0.2f + EffectPercentage * 2f;
    Lighting.AddLight(Player.Center, new Color(255, 80, 60).ToVector3() * lightStrength);
  }
}