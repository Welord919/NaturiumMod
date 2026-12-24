using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.StatusEffects;

public class BleedDebuff : ModBuff
{
    public override string Texture =>
        "NaturiumMod/Assets/StatusEffects/BleedDebuff";

    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;
        Main.buffNoSave[Type] = true;
        Main.buffNoTimeDisplay[Type] = false;
        BuffID.Sets.IsATagBuff[Type] = true;
    }
}