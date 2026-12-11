
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Crafted
{
    public class MineMole : BaseCardCrafted
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/MineMole";
        public override string CardSubtype => "Beast";
        public override string CardAttribute => "Earth";
        public override void SetDefaults()
        {
            base.SetDefaults();
        }

        public override bool? UseItem(Player player)
        {
            player.AddBuff(
                ModContent.BuffType<MineMoleBuff>(),
                2 * 60 * 60
            );

            return true;
        }
    }

    public class MineMoleBuff : ModBuff
    {
        public override string Texture => "NaturiumMod/Assets/BuffsDebuffs/Positive";

        public override void SetStaticDefaults()
        {
            Main.buffNoSave[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            // Lower pickSpeed means faster mining.
            player.pickSpeed -= 0.20f;
        }
    }
}
