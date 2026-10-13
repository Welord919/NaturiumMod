JASON MINIBOSS - NATURIUMMOD SOURCE PACKAGE

Contents
--------
Content/NPCs/Jason.cs
Content/Systems/JasonSpawnSystem.cs
Content/Projectiles/JasonsSpearProjectile.cs
Content/Projectiles/SlashersMacheteChargeProjectile.cs
Content/Items/Weapons/SlashersMachete.cs
Content/Items/Accessories/TornFlannel.cs
Localization/en-US.hjson

Gameplay
--------
* Jason has 6,500 HP, 34 defense, and slow movement.
* He can spawn once during a Blood Moon (the spawn flag resets after the Blood Moon ends).
* During a Solar Eclipse, he can spawn again after the previous Jason is gone. The code limits this to one living Jason at a time so spawn attempts do not flood the world.
* His close melee strike has a windup.
* His spear attack has a 10-second cooldown.
* When the player is far away, he can phase through dark smoke behind the player, charge, and execute a high-damage lunge/swing. The phase move has a 60-second cooldown.
* His loot includes thematic vanilla event drops, coins, and independent 1-in-4 chances for Slasher's Machete and Torn Flannel.
* Slasher's Machete charges while left click is held, then lunges when released. It attempts to use the existing NaturiumMod bleed buff by trying class names: Bleed, Bleeding, BleedBuff, BleedingBuff, BleedDebuff, BleedingDebuff, BleedStatus, or BleedingStatus. It does not create a new bleed buff. If your existing buff has a different class name, add that name to possibleNames in SlashersMacheteChargeProjectile.cs.
* Torn Flannel gives 10% endurance, +4 lifeRegen, +15% melee damage, +15% melee attack speed, and +10 melee crit. Direct sunlight halves the bonuses. The Solar Eclipse itself is treated as not being direct sunlight. The sunlight check tests for a clear vertical path to the sky.

Required textures
-----------------
The code references these PNG files; add your own sprite art at these paths:
* Assets/NPCs/Jason.png - a vertical sprite sheet with 8 equally sized frames, e.g. 50x82 per frame (total 50x656). The frame order used by code is: walking frames 0-3, idle 4, spear windup 5, melee windup 6, phase/strong swing 7.
* Assets/Projectiles/JasonsSpear.png - horizontal spear sprite.
* Assets/Items/Weapons/SlashersMachete.png - machete icon and held/lunge sprite. Draw the blade pointing right, centered vertically, since the projectile rotates this texture to its aim direction.
* Assets/Items/Accessories/TornFlannel.png - Torn Flannel inventory icon.

Installation
------------
Copy the Content and Localization folders into the NaturiumMod project, merging with existing folders. Do not remove RecipeHelper.cs or alter existing bleed code. If you already have an item or class with one of these class names, rename one of them to avoid duplicate C# types.

Notes
-----
This package has not been compiled against your local NaturiumMod project. The exact name of the existing bleed buff could not be identified from the searchable files, so the machete checks several likely class names. Also verify API names against your installed tModLoader version if your project targets a different release.
