using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Tiles.Blocks
{
    public class NibiricBrickTile : ModTile
    {
        public override string Texture => "NaturiumMod/Assets/Tiles/NibiricBrickTile";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = false;
            DustType = DustID.Marble;
            HitSound = SoundID.Tink;
            MineResist = 1.5f;
            MinPick = 105;

            AddMapEntry(new Color(220, 240, 255), Language.GetText("Nibiric Bricks"));

        }
    }
}
