using NaturiumMod.Content.NPCs;
using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.StatusEffects;

public class AntiGravityEffect : ModBuff
{
    public override string Texture =>
        "NaturiumMod/Assets/StatusEffects/CosmoMinionBuff";
        
    public override void SetStaticDefaults()
    {
        Main.debuff[Type] = true;
        Main.buffNoSave[Type] = true;
    }

    public override void Update(NPC npc, ref int buffIndex)
    {
        npc.velocity.Y -= 0.15f;
        npc.noGravity = true;
        npc.GetGlobalNPC<AntiGravityGlobalNPC>().HadAntiGravity = true;
    }
}
