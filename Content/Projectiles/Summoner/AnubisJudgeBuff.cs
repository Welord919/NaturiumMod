using Terraria;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Projectiles.Summoner;

public class AnubisJudgeBuff : ModBuff
{
    public override string Texture =>
        "NaturiumMod/Assets/StatusEffects/CosmoMinionBuff";

    public override void SetStaticDefaults()
    {
        Main.buffNoTimeDisplay[Type] = true;
        Main.buffNoSave[Type] = true;
    }

    public override void Update(Player player, ref int buffIndex)
    {
        // Keep buff alive only if Anubis Obelisk Sentry exists
        if (player.ownedProjectileCounts[ModContent.ProjectileType<ApophisObeliskSentry>()] > 0)
        {
            player.buffTime[buffIndex] = 18000;
            return;
        }

        player.DelBuff(buffIndex);
        buffIndex--;
    }
}