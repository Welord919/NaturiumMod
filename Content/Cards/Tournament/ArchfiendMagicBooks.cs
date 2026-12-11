using NaturiumMod.Content.Helpers;


using NaturiumMod.Content.Cards.Fusion;
using NaturiumMod.Content.Cards.Gear;
using NaturiumMod.Content.Cards.Systems;


using NaturiumMod.Content.Cards.LOB;




using NaturiumMod.Content.Items.Materials;


using Terraria;


using Terraria.DataStructures;


using Terraria.ID;


using Terraria.ModLoader;





namespace NaturiumMod.Content.Cards.Tournament


{


    /// <summary>


    /// Hardmode magic-weapon version of Summoned Skull.


    /// Uses the same attack helper/projectile as the original card.


    /// </summary>


    public class SSNecronomicon : ModItem


    {


        // Reuses the card art until a dedicated Necronomicon texture is added.


        public override string Texture =>


            "NaturiumMod/Assets/Items/Cards/SSNecronomicon";





        public override void SetDefaults()


        {


            Item.width = 32;


            Item.height = 32;


            Item.damage = 100;


            Item.DamageType = DamageClass.Magic;


            Item.mana = 12;


            Item.knockBack = 5f;


            Item.rare = ItemRarityID.Purple;


            Item.value = Item.buyPrice(gold: 13);





            Item.useStyle = ItemUseStyleID.Shoot;


            Item.useTime = 25;


            Item.useAnimation = 25;


            Item.UseSound = SoundID.Item8;


            Item.noMelee = true;


            Item.shootSpeed = 1f;


            Item.shoot = ModContent.ProjectileType<ArchfiendLightning>();


            Item.autoReuse = true;


        }


        public override void AddRecipes()


        {


            CreateRecipe()


                .AddIngredient(ModContent.ItemType<SummonedSkull>(), 10)


                .AddIngredient(ModContent.ItemType<DarkEssence>(), 25)


                .AddIngredient(ModContent.ItemType<Qliphite>(), 10)


                .AddIngredient(ItemID.BookofSkulls, 1)


                .AddTile(TileID.MythrilAnvil)


                .Register();


        }


        public override bool? UseItem(Player player)


        {


            ArchfiendAttackHelper.FireSummonedSkull(this, player, DamageClass.Magic);


            return true;


        }





        // UseItem performs the cursor strike itself, so avoid a duplicate shot.


        public override bool Shoot(


            Player player,


            EntitySource_ItemUse_WithAmmo source,


            Microsoft.Xna.Framework.Vector2 position,


            Microsoft.Xna.Framework.Vector2 velocity,


            int type,


            int damage,


            float knockback)


        {


            return false;


        }


    }





    public class BlackSkullDragonBook : ModItem


    {


        // Reuses the card art until a dedicated book texture is added.


        public override string Texture =>


            "NaturiumMod/Assets/Items/Cards/BSDBook";





        public override void SetDefaults()


        {


            Item.width = 32;


            Item.height = 32;


            Item.damage = 150;


            Item.DamageType = DamageClass.Magic;


            Item.mana = 20;


            Item.knockBack = 5f;


            Item.rare = ItemRarityID.Red;


            Item.value = Item.buyPrice(gold: 28);





            Item.useStyle = ItemUseStyleID.Shoot;


            Item.useTime = 25;


            Item.useAnimation = 25;


            Item.UseSound = SoundID.Item8;


            Item.noMelee = true;


            Item.shootSpeed = 1f;


            Item.shoot = ModContent.ProjectileType<ArchfiendLightning>();


            Item.autoReuse = true;


        }





        public override bool? UseItem(Player player)


        {


            ArchfiendAttackHelper.FireBlackSkullDragon(this, player, DamageClass.Magic);


            return true;


        }





        // UseItem creates all of the strikes. Prevent Terraria from adding one more.


        public override bool Shoot(


            Player player,


            EntitySource_ItemUse_WithAmmo source,


            Microsoft.Xna.Framework.Vector2 position,


            Microsoft.Xna.Framework.Vector2 velocity,


            int type,


            int damage,


            float knockback)


        {


            return false;


        }


        public override void AddRecipes()


        {


            CreateRecipe()


                .AddIngredient(ModContent.ItemType<BlackSkullDragon>(), 10)


                .AddIngredient(ModContent.ItemType<DarkEssence>(), 15)


                .AddIngredient(ModContent.ItemType<FireEssence>(), 15)


                .AddIngredient(ModContent.ItemType<Apoqliphite>(), 10)


                .AddIngredient(ModContent.ItemType<SSNecronomicon>(), 1)


                .AddTile(TileID.MythrilAnvil)


                .Register();


        }


    }


}


