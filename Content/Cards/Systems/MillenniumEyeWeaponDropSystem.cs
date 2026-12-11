using System;
using System.Collections.Generic;
using System.Linq;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Cards.Systems
{
    public interface IMillenniumEyeWeaponDropCard
    {
        float MillenniumEyeDropChance { get; }

        bool CanDropFromMillenniumEye(NPC npc);
    }

    public sealed class MillenniumEyeWeaponDropSystem : ModSystem
    {
        private sealed class DropEntry
        {
            public ModItem Item { get; }
            public IMillenniumEyeWeaponDropCard Hook { get; }

            public DropEntry(
                ModItem item,
                IMillenniumEyeWeaponDropCard hook)
            {
                Item = item;
                Hook = hook;
            }
        }

        private static readonly List<DropEntry> DropCards = new();

        public override void PostSetupContent()
        {
            DropCards.Clear();

            foreach (ModItem item in ModContent.GetContent<ModItem>())
            {
                if (item is IMillenniumEyeWeaponDropCard hook)
                {
                    DropCards.Add(new DropEntry(item, hook));
                }
            }
        }

        public static void TryDropCards(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient
                || npc == null)
            {
                return;
            }

            foreach (DropEntry entry in DropCards)
            {
                if (entry.Item == null || entry.Hook == null)
                    continue;

                if (!entry.Hook.CanDropFromMillenniumEye(npc))
                    continue;

                float chance = entry.Hook.MillenniumEyeDropChance;

                if (chance <= 0f)
                    continue;

                if (Main.rand.NextFloat() >= chance)
                    continue;

                Item.NewItem(
                    npc.GetSource_Loot(),
                    npc.getRect(),
                    entry.Item.Type
                );
            }
        }

        public override void Unload()
        {
            DropCards.Clear();
        }
    }

    public static class ThoriumBardEnemyHelper
    {
        private static readonly string[] BardRelatedNpcNames =
        {
            // Didgeridoo
            "grandthunderbird",
            "thegrandthunderbird",

            // Conch Shell
            "queenjellyfish",
            "thequeenjellyfish",

            // Sonar Cannon
            "viscount",

            // Lullaby
            "lycan",

            // Concertina
            "seashantysinger",

            // Snowstorm Banjo
            "snowsinga",

            // Sunflare Guitar
            "lefantome",

            // Cello
            "fallenbeholder",
            "coznix",

            // Cadaver's Cornet
            "lich",
            "thelich",

            // Bard accessory: Shock Absorber
            "graniteenergystorm"
        };

        private static string NormalizeNpcName(string name)
        {
            return new string(
                name.Where(char.IsLetterOrDigit).ToArray()
            ).ToLowerInvariant();
        }

        public static bool IsBardRelatedEnemy(NPC npc)
        {
            if (npc == null || npc.ModNPC == null)
                return false;

            // Only allow NPCs belonging to Thorium.
            if (!string.Equals(
                npc.ModNPC.Mod.Name,
                "ThoriumMod",
                StringComparison.Ordinal))
            {
                return false;
            }

            // Check the actual registered internal NPC name.
            string npcName = NormalizeNpcName(npc.ModNPC.Name);

            foreach (string candidate in BardRelatedNpcNames)
            {
                if (npcName.Contains(candidate))
                    return true;
            }

            return false;
        }

    }
}