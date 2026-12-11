using Terraria;
using Terraria.ID;

namespace NaturiumMod.Content.Cards.LOB;

public class Polymerization : BaseCardShortPrint
{
    public override string Texture => "NaturiumMod/Assets/Items/Cards/Fusion/Polymerization";
    public override string CardSubtype => "Spell";
    public override void SetDefaults()
    {
        Item.rare = ItemRarityID.Green;
    }
}