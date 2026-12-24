using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.StatusEffects;

public class PlagueInfusionEffectItem : GlobalItem
{
  public override bool InstancePerEntity => true;

  // Melee weapons that use item hitboxes
  public override void OnHitNPC(Item item, Player player, NPC target, NPC.HitInfo hit, int damageDone)
  {
    if (item.DamageType == DamageClass.Melee &&
        player.HasBuff(ModContent.BuffType<PlagueInfusionEffect>()))
    {
      ApplyDecay(target);
    }
  }

  private void ApplyDecay(NPC target)
  {
    target.AddBuff(ModContent.BuffType<DecayEffect>(), 300);

    var g = target.GetGlobalNPC<DecayEffectNPC>();
    g.HasDecay = true;
  }
}
