using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.StatusEffects;

public class PlagueInfusionEffect : ModBuff
{
    public override string Texture =>
        "NaturiumMod/Assets/StatusEffects/PlagueInfusionBuff";
        
    public override void SetStaticDefaults()
    {
        Main.buffNoSave[Type] = false;
        Main.debuff[Type] = false;
        Main.buffNoTimeDisplay[Type] = false;
    }
}