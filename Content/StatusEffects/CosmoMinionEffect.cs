using NaturiumMod.Content.Projectiles.Summoner;
using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.StatusEffects;

public class CosmoMinionEffect : ModBuff
{
    public override string Texture =>
        "NaturiumMod/Assets/StatusEffects/CosmoMinionBuff";

    public override void SetStaticDefaults()
    {
        Main.buffNoSave[Type] = true;        // Buff won't save when you exit the world
        Main.buffNoTimeDisplay[Type] = true; // Time remaining won't display on this buff
    }

    public override void Update(Player player, ref int buffIndex)
    {
        // If minions exist, reset buff time, otherwise remove the buff from the player
        if (player.ownedProjectileCounts[ModContent.ProjectileType<CosmoMinionProj>()] > 0)
        {
            player.buffTime[buffIndex] = 18000;
            return;
        }

        player.DelBuff(buffIndex);
        buffIndex--;
    }
}
