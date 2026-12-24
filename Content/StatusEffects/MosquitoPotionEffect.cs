using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.StatusEffects;

public class MosquitoPotionEffect : ModBuff
{
    public override string Texture =>
        "NaturiumMod/Assets/StatusEffects/MktPotionBuff";

    public override void Update(Player player, ref int buffIndex)
    {
        player.statDefense += 6;
        player.lifeRegen += 2;
    }
}
