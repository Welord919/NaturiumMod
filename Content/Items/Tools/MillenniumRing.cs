using Microsoft.Xna.Framework;
using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.Tiles;
using NaturiumMod.Content.Tiles.Ores;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.Tools
{
    public class MillenniumRing : ModItem
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Millennium/MillenniumRing";

        private enum RingMode
        {
            RareNPCs,
            RarestOre
        }

        private RingMode Mode
        {
            get => (RingMode)Main.LocalPlayer.GetModPlayer<RingModePlayer>().Mode;
            set => Main.LocalPlayer.GetModPlayer<RingModePlayer>().Mode = (int)value;
        }

        public override bool AltFunctionUse(Player player) => true;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;

            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useAnimation = 20;
            Item.useTime = 20;

            Item.rare = ItemRarityID.Yellow;
            Item.value = Item.buyPrice(gold: 5);

            Item.UseSound = SoundID.Item4;
            Item.mana = 20;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.LifeformAnalyzer, 1)
                .AddIngredient(ItemID.SpelunkerPotion, 10)
                .AddIngredient(ModContent.ItemType<MillenniumPiece>(), 25)
                .AddTile(TileID.Anvils)
                .Register();
        }

        public override bool CanUseItem(Player player)
        {
            // RIGHT CLICK → Change mode
            if (player.altFunctionUse == 2)
            {
                CycleMode(player);
                return false;
            }

            // LEFT CLICK → Perform search
            PerformSearch(player);
            return false;
        }

        // ------------------------------
        // MODE CYCLING
        // ------------------------------

        private void CycleMode(Player player)
        {
            Mode = (RingMode)(((int)Mode + 1) % 2);

            if (Main.myPlayer == player.whoAmI)
            {
                string modeName = Mode switch
                {
                    RingMode.RareNPCs => "Rare NPCs",
                    RingMode.RarestOre => "Rarest Ore",
                    _ => "Unknown"
                };

                Main.NewText(
                    $"Millennium Ring mode set to: {modeName}",
                    Color.Gold);
            }
        }

        // ------------------------------
        // SEARCH HANDLER
        // ------------------------------

        private void PerformSearch(Player player)
        {
            if (player.HasBuff(BuffID.Slow))
            {
                if (Main.myPlayer == player.whoAmI)
                {
                    Main.NewText(
                        "The Ring needs time to recharge...",
                        Color.Gray);
                }

                return;
            }

            switch (Mode)
            {
                case RingMode.RareNPCs:
                    SearchRareNPCs(player);
                    break;

                case RingMode.RarestOre:
                    SearchRarestOre(player);
                    break;
            }

            // 3 second cooldown
            player.AddBuff(BuffID.Slow, 180);
        }

        // ------------------------------
        // RARE NPC SEARCH
        // ------------------------------

        private void SearchRareNPCs(Player player)
        {
            NPC target = FindNearestRareNPC(player);

            if (target != null)
            {
                DrawDustBeam(
                    player.Center,
                    target.Center);

                int tiles =
                    (int)(
                        Vector2.Distance(
                            player.Center,
                            target.Center) / 16f);

                if (Main.myPlayer == player.whoAmI)
                {
                    Main.NewText(
                        $"The Ring points toward: {target.FullName} ({tiles} tiles away)",
                        Color.Gold);
                }
            }
            else
            {
                if (Main.myPlayer == player.whoAmI)
                {
                    Main.NewText(
                        "The Ring senses no rare NPCs nearby...",
                        Color.Gray);
                }
            }
        }

        private NPC FindNearestRareNPC(
            Player player,
            float maxRange = 3000f)
        {
            List<int> rareNPCs = new List<int>
            {
                // ------------------------------
                // Transforming NPCs
                // ------------------------------

                NPCID.LostGirl,
                NPCID.Nymph,

                // ------------------------------
                // Extremely rare overworld NPCs
                // ------------------------------

                NPCID.RuneWizard,
                NPCID.Tim,
                NPCID.Pinky,
                NPCID.DoctorBones,

                // ------------------------------
                // Dungeon rare enemies
                // ------------------------------

                NPCID.Paladin,
                NPCID.BoneLee,
                NPCID.SkeletonSniper,
                NPCID.TacticalSkeleton,
                NPCID.DiabolistRed,
                NPCID.DiabolistWhite,
                NPCID.Necromancer,
                NPCID.NecromancerArmored,
                NPCID.RaggedCaster,
                NPCID.RaggedCasterOpenCoat,

                // ------------------------------
                // Mimics
                // ------------------------------

                NPCID.Mimic,
                NPCID.BigMimicCorruption,
                NPCID.BigMimicCrimson,
                NPCID.BigMimicHallow,
                NPCID.BigMimicJungle,

                // ------------------------------
                // Bound NPCs
                // ------------------------------

                NPCID.BoundGoblin,
                NPCID.BoundWizard,
                NPCID.BoundMechanic,
                NPCID.WebbedStylist,

                // ------------------------------
                // Traveling NPCs
                // ------------------------------

                NPCID.TravellingMerchant,
                NPCID.SkeletonMerchant,

                // ------------------------------
                // Gold critters
                // ------------------------------

                NPCID.GoldBird,
                NPCID.GoldBunny,
                NPCID.GoldButterfly,
                NPCID.GoldDragonfly,
                NPCID.GoldFrog,
                NPCID.GoldGrasshopper,
                NPCID.GoldMouse,
                NPCID.GoldSeahorse,
                NPCID.SquirrelGold,
                NPCID.GoldWaterStrider,
                NPCID.GoldWorm,

                // ------------------------------
                // Hardmode rare enemies
                // ------------------------------

                NPCID.Moth,
                NPCID.IceGolem,
                NPCID.SandElemental,
                NPCID.RainbowSlime,

                // ------------------------------
                // Solar Eclipse
                // ------------------------------

                NPCID.Reaper,
                NPCID.Eyezor,
                NPCID.Nailhead,
                NPCID.Psycho,

                // ------------------------------
                // Pumpkin Moon
                // ------------------------------

                NPCID.HeadlessHorseman,

                // ------------------------------
                // Frost Moon
                // ------------------------------

                NPCID.Yeti,
                NPCID.Krampus
            };

            // ------------------------------
            // Calamity rare NPCs
            // ------------------------------

            AddCalamityRareNPCs(rareNPCs);

            // ------------------------------
            // Thorium rare NPCs
            // ------------------------------

            AddThoriumRareNPCs(rareNPCs);

            NPC best = null;
            float bestDist = maxRange;

            foreach (NPC npc in Main.npc)
            {
                if (!npc.active)
                    continue;

                if (!rareNPCs.Contains(npc.type))
                    continue;

                float dist =
                    Vector2.Distance(
                        player.Center,
                        npc.Center);

                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = npc;
                }
            }

            return best;
        }

        // ------------------------------
        // CALAMITY RARE NPCS
        // ------------------------------

        private void AddCalamityRareNPCs(List<int> rareNPCs)
        {
            if (!ModLoader.TryGetMod(
                    "CalamityMod",
                    out Mod calamity))
                return;

            void AddNPC(string name)
            {
                if (calamity.TryFind(
                        name,
                        out ModNPC npc))
                {
                    if (!rareNPCs.Contains(npc.Type))
                        rareNPCs.Add(npc.Type);
                }
            }

            AddNPC("ArmoredDigger");
            AddNPC("GiantClam");
            AddNPC("GiantClam2");
            AddNPC("EarthElemental");
            AddNPC("CloudElemental");
            AddNPC("SlimeGodCore");
            AddNPC("Crabulon");
            AddNPC("DesertScourge");
            AddNPC("PerforatorHive");
            AddNPC("HiveTumor");
            AddNPC("EaterofWorldsHead");
            AddNPC("EaterofWorldsBody");
            AddNPC("EaterofWorldsTail");
        }

        // ------------------------------
        // THORIUM RARE NPCS
        // ------------------------------

        private void AddThoriumRareNPCs(List<int> rareNPCs)
        {
            if (!ModLoader.TryGetMod(
                    "ThoriumMod",
                    out Mod thorium))
                return;

            void AddNPC(string name)
            {
                if (thorium.TryFind(
                        name,
                        out ModNPC npc))
                {
                    if (!rareNPCs.Contains(npc.Type))
                        rareNPCs.Add(npc.Type);
                }
            }

            // Special world formation
            AddNPC("BizarreRockFormation");

            // Rare / special encounters
            AddNPC("UnstableEnergyAnomaly");

            // Thorium encounters / bosses
            AddNPC("PatchWerk");
            AddNPC("CorpseBloom");
            AddNPC("BoreanStrider");
            AddNPC("AquaticHallucination");
            AddNPC("FallenBeholder");
            AddNPC("ForgottenOne");
            AddNPC("StarScouter");
            AddNPC("BuriedChampion");
            AddNPC("GrandThunderBird");
            AddNPC("QueenJellyfish");
            AddNPC("Viscount");
            AddNPC("Lich");
        }

        // ------------------------------
        // ORE RARITY ORDER
        // ------------------------------

        // Lower number = rarer / higher priority.
        private static readonly int[] OreRarityOrder =
        {
            // Vanilla endgame
            TileID.LunarOre,
            TileID.Chlorophyte,

            // Vanilla Hardmode
            TileID.Adamantite,
            TileID.Titanium,
            TileID.Orichalcum,
            TileID.Mythril,
            TileID.Palladium,
            TileID.Cobalt,

            // Naturium
            ModContent.TileType<NibiricCrystalTile>(),

            // Special vanilla
            TileID.LifeFruit,
            TileID.Heart,

            // Pre-Hardmode rare
            TileID.Hellstone,
            TileID.Meteorite,
            ModContent.TileType<NaturiumOreTile>(),
            TileID.Crimtane,
            TileID.Demonite,

            // Pre-Hardmode common
            TileID.Platinum,
            TileID.Gold,
            TileID.Tungsten,
            TileID.Silver,
            TileID.Lead,
            TileID.Iron,
            TileID.Tin,
            TileID.Copper
        };

        // ------------------------------
        // ORE SEARCH
        // ------------------------------

        private void SearchRarestOre(Player player)
        {
            Point? orePos =
                FindRarestOre(player);

            if (!orePos.HasValue)
            {
                if (Main.myPlayer == player.whoAmI)
                {
                    Main.NewText(
                        "The Ring senses no ores nearby...",
                        Color.Gray);
                }

                return;
            }

            Vector2 worldPos =
                orePos.Value.ToVector2() * 16f;

            DrawDustBeam(
                player.Center,
                worldPos);

            Tile tile =
                Framing.GetTileSafely(
                    orePos.Value.X,
                    orePos.Value.Y);

            string oreName =
                GetOreName(tile.TileType);

            int tiles =
                (int)(
                    Vector2.Distance(
                        player.Center,
                        worldPos) / 16f);

            if (Main.myPlayer == player.whoAmI)
            {
                Main.NewText(
                    $"Rarest ore nearby: {oreName} ({tiles} tiles away)",
                    Color.Gold);
            }
        }

        // ------------------------------
        // FIND RAREST ORE
        // ------------------------------

        private Point? FindRarestOre(
            Player player,
            int scanRadius = 120)
        {
            Point playerTile =
                player.Center.ToTileCoordinates();

            Point? bestPoint = null;

            int bestRarityIndex =
                int.MaxValue;

            float bestDist =
                float.MaxValue;

            List<int> modOres =
                new List<int>();

            // ------------------------------
            // Optional mod ores
            // ------------------------------

            AddCalamityOres(modOres);
            AddThoriumOres(modOres);

            // ------------------------------
            // Search world
            // ------------------------------

            for (int x = -scanRadius;
                 x <= scanRadius;
                 x++)
            {
                for (int y = -scanRadius;
                     y <= scanRadius;
                     y++)
                {
                    int checkX =
                        playerTile.X + x;

                    int checkY =
                        playerTile.Y + y;

                    if (!WorldGen.InWorld(
                            checkX,
                            checkY))
                        continue;

                    Tile tile =
                        Framing.GetTileSafely(
                            checkX,
                            checkY);

                    if (!tile.HasTile)
                        continue;

                    int type =
                        tile.TileType;

                    int rarityIndex =
                        Array.IndexOf(
                            OreRarityOrder,
                            type);

                    // Mod ores are higher priority
                    // than vanilla ores.
                    if (rarityIndex == -1 &&
                        modOres.Contains(type))
                    {
                        rarityIndex = -2;
                    }

                    if (rarityIndex == -1)
                        continue;

                    float dist =
                        Vector2.Distance(
                            player.Center,
                            new Vector2(
                                checkX * 16,
                                checkY * 16));

                    if (rarityIndex < bestRarityIndex ||
                        rarityIndex == bestRarityIndex &&
                        dist < bestDist)
                    {
                        bestRarityIndex =
                            rarityIndex;

                        bestDist =
                            dist;

                        bestPoint =
                            new Point(
                                checkX,
                                checkY);
                    }
                }
            }

            return bestPoint;
        }

        // ------------------------------
        // CALAMITY ORES
        // ------------------------------

        private void AddCalamityOres(
            List<int> modOres)
        {
            if (!ModLoader.TryGetMod(
                    "CalamityMod",
                    out Mod calamity))
                return;

            void AddOre(string name)
            {
                if (calamity.TryFind(
                        name,
                        out ModTile tile))
                {
                    if (!modOres.Contains(tile.Type))
                        modOres.Add(tile.Type);
                }
            }

            // Known Calamity ores
            AddOre("AerialiteOre");
            AddOre("DisenchantedAerialiteOre");
            AddOre("CryonicOre");
            AddOre("PerennialOre");
            AddOre("ScoriaOre");
            AddOre("AstralOre");
            AddOre("HallowedOre");
            AddOre("UelibloomOre");
            AddOre("AuricOre");

            // Exodium has had differing names
            AddOre("ExodiumCluster");
            AddOre("ExodiumOre");

            // Special ores
            AddOre("SeaPrism");
            AddOre("InfernalSuevite");

            // ------------------------------
            // Automatic Calamity discovery
            // ------------------------------

            foreach (ModTile tile in calamity.GetContent<ModTile>())
            {
                string name =
                    tile.Name.ToLowerInvariant();

                bool isOre =
                    name.Contains("ore") ||
                    name.Contains("chunk") ||
                    name.Contains("seaprism") ||
                    name.Contains("suevite") ||
                    name.Contains("exodium");

                if (isOre &&
                    !modOres.Contains(tile.Type))
                {
                    modOres.Add(tile.Type);
                }
            }
        }

        // ------------------------------
        // THORIUM ORES
        // ------------------------------

        private void AddThoriumOres(List<int> modOres)
        {
            if (!ModLoader.TryGetMod(
                    "ThoriumMod",
                    out Mod thorium))
                return;

            void AddOre(string name)
            {
                if (thorium.TryFind(name, out ModTile tile))
                {
                    if (!modOres.Contains(tile.Type))
                        modOres.Add(tile.Type);
                }
            }

            // ------------------------------
            // Known Thorium resources
            // ------------------------------

            AddOre("ThoriumOre");
            AddOre("SmoothCoal");
            AddOre("LifeQuartz");

            AddOre("Aquaite");
            AddOre("AquaiteOre");

            AddOre("MossyGold");
            AddOre("MossyGoldOre");

            AddOre("MossyPlatinum");
            AddOre("MossyPlatinumOre");

            AddOre("Lodestone");
            AddOre("LodestoneChunk");

            AddOre("Valadium");
            AddOre("ValadiumChunk");

            AddOre("Illumite");
            AddOre("IllumiteChunk");

            // ------------------------------
            // Automatic Thorium detection
            // ------------------------------

            foreach (ModTile tile in thorium.GetContent<ModTile>())
            {
                string name = tile.Name.ToLowerInvariant();

                bool isResource =
                    name.Contains("thoriumore") ||
                    name.Contains("smoothcoal") ||
                    name.Contains("lifequartz") ||
                    name.Contains("aquaite") ||
                    name.Contains("mossygold") ||
                    name.Contains("mossyplatinum") ||
                    name.Contains("lodestone") ||
                    name.Contains("valadium") ||
                    name.Contains("illumite") ||
                    name.Contains("ore") ||
                    name.Contains("chunk");

                if (isResource &&
                    !modOres.Contains(tile.Type))
                {
                    modOres.Add(tile.Type);
                }
            }
        }

        // ------------------------------
        // ORE DISPLAY NAME
        // ------------------------------

        private string GetOreName(
            int tileType)
        {
            // ------------------------------
            // Naturium
            // ------------------------------

            if (tileType ==
                ModContent.TileType<NaturiumOreTile>())
            {
                return "Naturium Ore";
            }

            if (tileType ==
                ModContent.TileType<NibiricCrystalTile>())
            {
                return "Nibiric Crystal";
            }

            // ------------------------------
            // Calamity
            // ------------------------------

            if (ModLoader.TryGetMod(
                    "CalamityMod",
                    out Mod calamity))
            {
                if (TryGetTileName(
                        calamity,
                        tileType,
                        "AerialiteOre",
                        out _))
                    return "Aerialite Ore";

                if (TryGetTileName(
                        calamity,
                        tileType,
                        "DisenchantedAerialiteOre",
                        out _))
                    return "Disenchanted Aerialite Ore";

                if (TryGetTileName(
                        calamity,
                        tileType,
                        "CryonicOre",
                        out _))
                    return "Cryonic Ore";

                if (TryGetTileName(
                        calamity,
                        tileType,
                        "PerennialOre",
                        out _))
                    return "Perennial Ore";

                if (TryGetTileName(
                        calamity,
                        tileType,
                        "ScoriaOre",
                        out _))
                    return "Scoria Ore";

                if (TryGetTileName(
                        calamity,
                        tileType,
                        "AstralOre",
                        out _))
                    return "Astral Ore";

                if (TryGetTileName(
                        calamity,
                        tileType,
                        "UelibloomOre",
                        out _))
                    return "Uelibloom Ore";

                if (TryGetTileName(
                        calamity,
                        tileType,
                        "AuricOre",
                        out _))
                    return "Auric Ore";

                if (TryGetTileName(
                        calamity,
                        tileType,
                        "ExodiumCluster",
                        out _))
                    return "Exodium Cluster";

                if (TryGetTileName(
                        calamity,
                        tileType,
                        "ExodiumOre",
                        out _))
                    return "Exodium Cluster";

                if (TryGetTileName(
                        calamity,
                        tileType,
                        "SeaPrism",
                        out _))
                    return "Sea Prism";

                if (TryGetTileName(
                        calamity,
                        tileType,
                        "InfernalSuevite",
                        out _))
                    return "Infernal Suevite";

                // Automatic fallback
                foreach (ModTile tile in calamity.GetContent<ModTile>())
                {
                    if (tile.Type != tileType)
                        continue;

                    string name =
                        tile.Name.ToLowerInvariant();

                    if (name.Contains("ore") ||
                        name.Contains("chunk") ||
                        name.Contains("seaprism") ||
                        name.Contains("suevite") ||
                        name.Contains("exodium"))
                    {
                        return CleanModOreName(
                            tile.Name);
                    }
                }
            }

            // ------------------------------
            // Thorium
            // ------------------------------

            if (ModLoader.TryGetMod(
                    "ThoriumMod",
                    out Mod thorium))
            {
                foreach (ModTile tile in thorium.GetContent<ModTile>())
                {
                    if (tile.Type != tileType)
                        continue;

                    string name =
                        tile.Name.ToLowerInvariant();

                    if (name.Contains("thoriumore"))
                        return "Thorium Ore";

                    if (name.Contains("smoothcoal"))
                        return "Smooth Coal";

                    if (name.Contains("lifequartz"))
                        return "Life Quartz";

                    if (name.Contains("aquaite"))
                        return "Aquaite";

                    if (name.Contains("mossygold"))
                        return "Mossy Gold Ore";

                    if (name.Contains("mossyplatinum"))
                        return "Mossy Platinum Ore";

                    if (name.Contains("lodestone"))
                        return "Lodestone Chunk";

                    if (name.Contains("valadium"))
                        return "Valadium Chunk";

                    if (name.Contains("illumite"))
                        return "Illumite Chunk";

                    // Generic fallback
                    if (name.Contains("ore") ||
                        name.Contains("chunk"))
                    {
                        return CleanModOreName(tile.Name);
                    }
                }
            }

            // ------------------------------
            // Vanilla
            // ------------------------------

            return tileType switch
            {
                TileID.LunarOre =>
                    "Luminite",

                TileID.Chlorophyte =>
                    "Chlorophyte",

                TileID.Adamantite =>
                    "Adamantite",

                TileID.Titanium =>
                    "Titanium",

                TileID.Orichalcum =>
                    "Orichalcum",

                TileID.Mythril =>
                    "Mythril",

                TileID.Palladium =>
                    "Palladium",

                TileID.Cobalt =>
                    "Cobalt",

                TileID.LifeFruit =>
                    "Life Fruit",

                TileID.Heart =>
                    "Life Crystal",

                TileID.Hellstone =>
                    "Hellstone",

                TileID.Meteorite =>
                    "Meteorite",

                TileID.Crimtane =>
                    "Crimtane",

                TileID.Demonite =>
                    "Demonite",

                TileID.Platinum =>
                    "Platinum",

                TileID.Gold =>
                    "Gold",

                TileID.Tungsten =>
                    "Tungsten",

                TileID.Silver =>
                    "Silver",

                TileID.Lead =>
                    "Lead",

                TileID.Iron =>
                    "Iron",

                TileID.Tin =>
                    "Tin",

                TileID.Copper =>
                    "Copper",

                _ =>
                    "Unknown Ore"
            };
        }

        // ------------------------------
        // GET MOD TILE
        // ------------------------------

        private bool TryGetTileName(
            Mod mod,
            int tileType,
            string internalName,
            out ModTile tile)
        {
            if (mod.TryFind(
                    internalName,
                    out tile))
            {
                return tile.Type == tileType;
            }

            tile = null;
            return false;
        }

        // ------------------------------
        // CLEAN MOD ORE NAME
        // ------------------------------

        private string CleanModOreName(
            string name)
        {
            if (string.IsNullOrEmpty(name))
                return "Unknown Ore";

            string result = name;

            for (int i = result.Length - 1;
                 i > 0;
                 i--)
            {
                if (char.IsUpper(result[i]) &&
                    !char.IsUpper(result[i - 1]))
                {
                    result =
                        result.Insert(i, " ");
                }
            }

            return result;
        }

        // ------------------------------
        // DRAW BEAM
        // ------------------------------

        private void DrawDustBeam(
            Vector2 start,
            Vector2 end)
        {
            Vector2 direction =
                (end - start)
                .SafeNormalize(Vector2.Zero);

            float distance =
                Vector2.Distance(
                    start,
                    end);

            for (float i = 0;
                 i < distance;
                 i += 8f)
            {
                Vector2 pos =
                    start + direction * i;

                Dust d =
                    Dust.NewDustPerfect(
                        pos,
                        DustID.GoldFlame,
                        Vector2.Zero,
                        150,
                        Color.Yellow,
                        1.3f);

                d.noGravity = true;
            }
        }
    }

    // ------------------------------
    // RING MODE PLAYER
    // ------------------------------

    public class RingModePlayer : ModPlayer
    {
        public int Mode = 0;
    }
}