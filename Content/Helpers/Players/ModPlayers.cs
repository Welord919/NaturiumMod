using Terraria.ModLoader;

namespace NaturiumMod.Content.Helpers;

public class ModPlayers : ModPlayer
{
    public bool HasUltimateBuild { get; set; }

    public override void ResetEffects()
    {
        HasUltimateBuild = false;
    }
}
