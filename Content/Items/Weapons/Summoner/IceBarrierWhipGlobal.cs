using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Weapons.Summoner;

// Adds magic scaling to a summon weapon
public class IceBarrierWhipGlobal : GlobalItem
{
  public float MagicScaling { get; set; }
  public override bool InstancePerEntity =>
      true;

  public override void ModifyWeaponDamage(Item item, Player player, ref StatModifier damage)
  {
    if (MagicScaling > 0f)
    {
      damage += player.GetDamage(DamageClass.Magic).Additive * MagicScaling;
    }
  }
}