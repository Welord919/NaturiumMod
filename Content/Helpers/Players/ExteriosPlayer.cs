using Terraria.ModLoader;

namespace NaturiumMod.Content.Helpers;

public class ExteriosPlayer : ModPlayer
{
  public bool HasExteriosMedallion { get; set; }

  public override void ResetEffects()
  {
    HasExteriosMedallion = false;
  }
}