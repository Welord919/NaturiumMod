using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Crossmod.Buffs
{
    public class ToonEncoreBuff : ModBuff
    {
        public override string Texture => "NaturiumMod/Assets/Crossmod/ToonEncoreBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Generic) += 0.06f;
            player.moveSpeed += 0.10f;

            // Subtle pink-and-gold sparkles while the six-second team buff is active.
            if (Main.GameUpdateCount % 12UL == 0UL)
            {
                Vector2 position = player.Center + new Vector2(
                    Main.rand.NextFloat(-player.width * 0.45f, player.width * 0.45f),
                    Main.rand.NextFloat(-player.height * 0.45f, player.height * 0.2f));

                Dust dust = Dust.NewDustPerfect(
                    position,
                    Main.rand.NextBool(2) ? DustID.PinkTorch : DustID.GoldFlame,
                    new Vector2(Main.rand.NextFloat(-0.6f, 0.6f), Main.rand.NextFloat(-1.8f, -0.4f)),
                    0,
                    Color.White,
                    0.9f);
                dust.noGravity = true;
            }
        }
    }
}
