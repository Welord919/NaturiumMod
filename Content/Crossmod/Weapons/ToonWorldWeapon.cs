using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ThoriumMod;
using ThoriumMod.Items;
using NaturiumMod.Content.Items.Materials;
using ThoriumMod.Items.Titan;
using NaturiumMod.Content.Cards.Crafted;
using NaturiumMod.Content.Crossmod.Projectiles;

namespace NaturiumMod.Content.Crossmod.Weapons
{
    [ExtendsFromMod("ThoriumMod")]
    [JITWhenModsEnabled("ThoriumMod")]
    public class ToonWorldWeapon : BardItem
    {
        public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("ThoriumMod");

        public override BardInstrumentType InstrumentType => BardInstrumentType.Other;

        public override string Texture => "NaturiumMod/Assets/Crossmod/ToonWorldWeapon";

        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetBardDefaults()
        {
            Item.width = 42;
            Item.height = 38;
            Item.damage = 75;
            Item.DamageType = BardDamage.Instance;
            Item.knockBack = 2.5f;
            Item.crit = 5;

            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.autoReuse = true;
            Item.noMelee = true;
            Item.noUseGraphic = false;

            Item.shoot = ModContent.ProjectileType<ToonNoteProjectile>();
            Item.shootSpeed = 8f;
            Item.UseSound = SoundID.Item8;

            Item.value = Item.sellPrice(gold: 8);
            Item.rare = ItemRarityID.Green;
            InspirationCost = 1;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<Qliphite>(), 10)
                .AddIngredient(ModContent.ItemType<ToonWorldCard>(), 10)
                .AddIngredient(ItemID.Book, 5)
                .AddIngredient(ItemID.SoulofSight, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
