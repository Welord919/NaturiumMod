using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.StatusEffects;

public class DecayEffect : ModBuff
{
    public override string Texture =>
        "NaturiumMod/Assets/StatusEffects/DecayDebuff";
        
    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;          // It's a debuff
        Main.buffNoSave[Type] = true;      // Doesn't persist on reload
        Main.buffNoTimeDisplay[Type] = false;
        BuffID.Sets.IsATagBuff[Type] = true; // Allows minions to benefit
    }
}
