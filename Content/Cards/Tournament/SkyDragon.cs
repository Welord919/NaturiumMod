using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Tournament
{
    public class SkyDragon : BaseCardRare
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/TournamentPacks/SkyDragon";
        public override string CardSubtype => "Dragon";
        public override string CardAttribute => "Wind";

        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.buffType = ModContent.BuffType<SkyDragonBuff>();
            Item.buffTime = 60 * 60 * 5;
            Item.rare = ItemRarityID.Blue;
        }

        public override bool CanUseItem(Player player)
        {
            return !player.HasBuff(Item.buffType);
        }

        public override bool? UseItem(Player player)
        {
            return true;
        }
    }

    public class SkyDragonBuff : ModBuff
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/TournamentPacks/SkyDragonBuff";

        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = false;
            Main.debuff[Type] = false;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.jumpSpeedBoost += 2f;
            player.thorns += 1f;
            player.GetJumpState(ExtraJump.CloudInABottle).Enable();
        }
    }
}