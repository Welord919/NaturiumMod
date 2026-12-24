using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Materials;

public class Theiamaterial : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Materials/Theiamaterial";

    public override void SetStaticDefaults()
    {
        CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 5;
    }

    public override void SetDefaults()
    {
        Item.Size = new(20, 20);
        Item.maxStack = 999;
        Item.value = Item.buyPrice(silver: 5);
        Item.rare = ItemRarityID.Orange;
    }
}