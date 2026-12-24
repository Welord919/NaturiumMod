using NaturiumMod.Content.StatusEffects;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace NaturiumMod.Content.NPCs.MiniBosses;

/// <summary>
/// A torn flannel accessory dropped by Jason. Its bonuses are halved in
/// direct daytime sunlight (the Solar Eclipse itself does not count as sunlight).
/// Required texture: Assets/Items/Accessories/TornFlannel.png.
/// </summary>
public class TornShirt : ModItem
{
    public override string Texture =>
        "NaturiumMod/Assets/Items/Weapons/JasonShirt";

    public override void SetDefaults()
    {
        Item.width = 26;
        Item.height = 28;
        Item.accessory = true;
        Item.rare = ItemRarityID.LightRed;
        Item.value = Item.buyPrice(gold: 8);
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        float multiplier = TornShirtPlayer.IsInDirectSunlight(player) ? 0.5f : 1f;

        player.endurance += 0.10f * multiplier;                       // 10% damage reduction
        player.lifeRegen += (int)(4f * multiplier);                   // 2 HP/sec normally; 1 in sunlight
        player.GetDamage(DamageClass.Melee) += 0.15f * multiplier;    // +15% melee damage
        player.GetAttackSpeed(DamageClass.Melee) += 0.15f * multiplier;
        player.GetCritChance(DamageClass.Melee) += 10f * multiplier;
        player.GetModPlayer<BleedProcPlayer>().TornShirtEquipped = true;
    }
}