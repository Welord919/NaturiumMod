using Terraria.ModLoader;

namespace NaturiumMod.Content.Helpers;

public class StarsteelPlayer : ModPlayer
{
    public int StarsteelCooldown { get; set; }

    public override void ResetEffects()
    {
        if (StarsteelCooldown > 0)
        {
            StarsteelCooldown--;
        }
    }
}