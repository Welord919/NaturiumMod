using Microsoft.Xna.Framework;
using NaturiumMod.Content.NPCs.TownNPCS;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace NaturiumMod.Content.Tiles.Furniture;

public class MillenniumScaleTile : ModTile
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Millennium/MillenniumScale";

    public override void SetStaticDefaults()
    {
        Main.tileFrameImportant[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileLavaDeath[Type] = false;

        TileObjectData.newTile.CopyFrom(TileObjectData.Style3x2);
        TileObjectData.newTile.CoordinateHeights = [16, 16];
        TileObjectData.addTile(Type);

        AddMapEntry(new Color(90, 180, 80), Language.GetText("Millennium Scale"));
    }

    public override bool RightClick(int i, int j)
    {
        Player player = Main.LocalPlayer;

        float luck = player.luck;
        int kills = CardQuestWorld.totalCardDamageKills;
        Main.NewText($"The Millennium Scale judges your soul...\nLuck: {luck:F2}\nCard Damage kills in this world: {kills}", new Color(255, 230, 120));

        Terraria.Audio.SoundEngine.PlaySound(SoundID.Item29, player.Center);
        return true;
    }
}
