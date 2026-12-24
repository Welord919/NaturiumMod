using NaturiumMod.Content.StatusEffects;
using NaturiumMod.Content.Cards.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using NaturiumMod.Content.NPCs.Enemies;

namespace NaturiumMod.Content.Cards.Drops
{
    public class PlaguespreaderCard : BaseCardSuper, IMillenniumEyeWeaponDropCard
    {
        float IMillenniumEyeWeaponDropCard.MillenniumEyeDropChance
    => 0.25f;
        bool IMillenniumEyeWeaponDropCard.CanDropFromMillenniumEye(NPC npc)
            => npc.type == ModContent.NPCType<Plaguespreader>();
        public override string Texture => "NaturiumMod/Assets/Items/Cards/NPCDrop/PlaguespreaderCard";
        public override void SetDefaults()
        {
            base.SetDefaults();
            Item.rare = ItemRarityID.Lime;
            Item.value = Item.buyPrice(silver: 25);
            Item.buffType = ModContent.BuffType<PlagueInfusionEffect>();
            Item.buffTime = 60 * 60 * 6;
        }
    }
}
