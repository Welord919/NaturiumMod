using NaturiumMod.Content.Items.Materials;
using NaturiumMod.Content.NPCs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Crafted
{
    public class NibiruThePrimalBeing : BaseCardCrafted
    {
        public override string Texture =>
            "NaturiumMod/Assets/Items/Cards/Crafted/NibiruCard";

        public override string CardSubtype => "Rock";

        public override string CardAttribute => "Light";
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 3;
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12; // This helps sort inventory know that this is a boss summoning Item.
        }
        public override void SetDefaults()
        {
            base.SetDefaults();

            // Boss summoning card settings.
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.useTime = 30;
            Item.useAnimation = 30;

            Item.consumable = true;
            Item.maxStack = 1;

            Item.UseSound = SoundID.Roar;
        }
        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
        {
            itemGroup = ContentSamples.CreativeHelper.ItemGroup.BossSpawners;
        }
        public override bool CanUseItem(Player player)
        {
            // Do not allow another Nibiru while one is alive.
            return !NPC.AnyNPCs(
                ModContent.NPCType<Nibiru>()
            );
        }

        public override bool? UseItem(Player player)
        {
            int nibiruType =
                ModContent.NPCType<Nibiru>();

            // Extra safety check before spawning.
            if (NPC.AnyNPCs(nibiruType))
                return false;

            // Spawn the boss on the server or in single-player.
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                NPC.SpawnOnPlayer(
                    player.whoAmI,
                    nibiruType
                );
            }

            return true;
        }
        public override void AddRecipes()
        {
            CreateRecipe(1)
                .AddIngredient(ModContent.ItemType<NibiricCrystal>(), 50)
                .AddIngredient(ItemID.MeteoriteBar, 5)
                .AddIngredient(ItemID.FallenStar, 5)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}