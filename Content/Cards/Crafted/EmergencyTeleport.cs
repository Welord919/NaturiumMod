using Microsoft.Xna.Framework;
using System.Collections.Generic;
using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Systems;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Crafted;

public class EmergencyTeleport : BaseCardCrafted
{
    public override string Texture => "NaturiumMod/Assets/Items/Cards/Crafted/EmergencyTeleport";

    public override string CardAttribute => "Spell";

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        tooltips.Add(new TooltipLine(Mod, "Description", "Teleports NPCs to their assigned homes."));
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.UseSound = SoundID.Item8;
    }

    public override bool? UseItem(Player player)
    {
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return true;

        foreach (NPC npc in Main.npc)
        {
            if (!npc.active || npc.homeTileX < 0 || npc.homeTileY < 0)
                continue;

            npc.position = new Vector2(
                npc.homeTileX * 16f + 8f - npc.width / 2f,
                npc.homeTileY * 16f - npc.height
            );
            npc.velocity = Vector2.Zero;
            npc.netUpdate = true;
        }

        return true;
    }

    public override void AddRecipes()
    {
        CreateRecipe(10)
            .AddIngredient(ItemID.MagicMirror, 1)
            .AddIngredient(ItemID.RecallPotion, 13)
            .AddIngredient(ModContent.ItemType<SpellEssence>(), 13)
            .AddTile(ModContent.TileType<FusionAltarTile>())
            .Register();
    }
}
