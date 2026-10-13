using NaturiumMod.Content.Helpers;
using NaturiumMod.Content.Items.Cards;
using NaturiumMod.Content.Items.Cards.Fusion;
using NaturiumMod.Content.Items.Cards.LOB.UltraRares;
using NaturiumMod.Content.Items.Materials;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.Items.CardSpecific.Accessories
{
    public class REBDRing : ModItem
    {
        public override string Texture => "NaturiumMod/Assets/Items/Cards/LOB/REBDRing";

        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 26;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.buyPrice(gold: 5);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            var fireDamage = player.GetModPlayer<FireDamagePlayer>();

            fireDamage.REBDBoost *= 1.25f;
            fireDamage.FireCardDamage *= 1.1f;
            fireDamage.FireWeaponDamage *= 1.1f;

            player.GetModPlayer<REBDRingPlayer>().rebdRingActive = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<REBDFang>(), 1)
                .AddIngredient(ModContent.ItemType<FireEssence>(), 15)
                .AddIngredient(ModContent.ItemType<DarkEssence>(), 15)
                .AddIngredient(ModContent.ItemType<Helshadium>(), 5)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }

        public override bool CanAccessoryBeEquippedWith(
            Item equippedItem,
            Item incomingItem,
            Player player)
        {
            int fang = ModContent.ItemType<REBDFang>();

            return incomingItem.type != fang;
        }
    }

    public class REBDRingPlayer : ModPlayer
    {
        public bool rebdRingActive;

        public override void ResetEffects()
        {
            rebdRingActive = false;
        }

        public void ReduceSummoningSickness(bool killedWithREBD)
        {
            if (!rebdRingActive)
                return;

            int buffID = ModContent.BuffType<SummoningSickness>();
            int index = Player.FindBuffIndex(buffID);

            if (index == -1)
                return;

            int current = Player.buffTime[index];

            var ssReduction = Player.GetModPlayer<SSReduction>();

            if (!ssReduction.OriginalBuffTimes.ContainsKey(buffID))
                ssReduction.OriginalBuffTimes[buffID] = current;

            int original = ssReduction.OriginalBuffTimes[buffID];

            // REBD kill
            if (killedWithREBD)
            {
                int newTime = (int)(current * 0.95f);
                Player.buffTime[index] = Math.Max(1, newTime);
                return;
            }

            // Normal kill
            int minAllowed = (int)(original * 0.5f);
            int proposed = (int)(current * 0.97f);

            if (proposed < minAllowed)
                proposed = minAllowed;

            Player.buffTime[index] = Math.Min(current, proposed);
        }
    }

    public class SSReduction : ModPlayer
    {
        public Dictionary<int, int> OriginalBuffTimes = new();

        public override void PostUpdateBuffs()
        {
            for (int i = 0; i < Player.buffTime.Length; i++)
            {
                int type = Player.buffType[i];

                if (type > 0 && Player.buffTime[i] > 0)
                {
                    if (!OriginalBuffTimes.ContainsKey(type))
                        OriginalBuffTimes[type] = Player.buffTime[i];
                }
            }

            var keysToRemove = new List<int>();

            foreach (var kvp in OriginalBuffTimes)
            {
                if (!Player.HasBuff(kvp.Key))
                    keysToRemove.Add(kvp.Key);
            }

            foreach (int key in keysToRemove)
                OriginalBuffTimes.Remove(key);
        }
    }

    public class REBDProjTag : GlobalProjectile
    {
        public bool isREBD;

        public override bool InstancePerEntity => true;
    }

    public class REBDGlobalProj : GlobalProjectile
    {
        public override void OnHitNPC(
            Projectile proj,
            NPC target,
            NPC.HitInfo hit,
            int damageDone)
        {
            if (!proj.GetGlobalProjectile<REBDProjTag>().isREBD)
                return;

            target.AddBuff(BuffID.OnFire, 180);

            Player owner = Main.player[proj.owner];

            owner.GetModPlayer<REBDRingPlayer>()
                .ReduceSummoningSickness(true);
        }
    }
}