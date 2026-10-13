using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace NaturiumMod.Content.Helpers
{
    public class NaturiumConfig : ModConfig
    {
        public override ConfigScope Mode => ConfigScope.ServerSide;

        [DefaultValue(true)]
        public bool Structures { get; set; }

        [DefaultValue(true)]
        public bool Summons { get; set; }

        [DefaultValue(true)]
        public bool StarterBag { get; set; }

        [DefaultValue(false)]
        public bool InstantRespawn;
    }

}


