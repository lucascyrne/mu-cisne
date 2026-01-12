// <copyright file="MerchantStores.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.Persistence.Initialization.VersionSeasonSix;

using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.Persistence.Initialization.Items;

/// <summary>
/// The initialization of all NPCs merchant stores.
/// 
/// PRICING SYSTEM:
/// - Premium Shop (NPC #350): Uses default ItemPriceCalculator (currently supports Souls).
///   Future implementation will differentiate cash-based transactions once a currency system is added.
/// - Premium Free Shop (NPC #351): Uses default ItemPriceCalculator with Souls currency.
///   Provides mid-game equipment at affordable prices for progression.
/// 
/// The ItemPriceCalculator automatically determines prices based on item rarity, level, and options.
/// To implement cash-based purchases, extend the pricing logic in ItemPriceCalculator or BuyNpcItemAction.
/// </summary>
internal partial class NpcInitialization
{
    /// <inheritdoc />
    protected override ItemStorage CreatePotionGirlItemStorage(short number)
    {
        List<Item> itemList = new ()
        {
            this.ItemHelper.CreatePotion(0, 0, 1, 0),     // Apple +0 x1
            this.ItemHelper.CreatePotion(8, 0, 3, 0),     // Apple +0 x3
            this.ItemHelper.CreatePotion(16, 0, 1, 1),    // Apple +1 x1
            this.ItemHelper.CreatePotion(20, 0, 3, 1),    // Apple +1 x3

            this.ItemHelper.CreatePotion(1, 1, 100, 0),   // Small Healing Potion +0 x100
            this.ItemHelper.CreatePotion(9, 1, 100, 0),   // Small Healing Potion +0 x100
            this.ItemHelper.CreatePotion(17, 1, 100, 1),  // Small Healing Potion +1 x100
            this.ItemHelper.CreatePotion(21, 1, 100, 1),  // Small Healing Potion +1 x100

            this.ItemHelper.CreatePotion(2, 2, 100, 0),   // Medium Healing Potion +0 x100
            this.ItemHelper.CreatePotion(10, 2, 100, 0),  // Medium Healing Potion +0 x100
            this.ItemHelper.CreatePotion(18, 2, 100, 1),  // Medium Healing Potion +1 x100
            this.ItemHelper.CreatePotion(22, 2, 100, 1),  // Medium Healing Potion +1 x100

            this.ItemHelper.CreatePotion(3, 3, 100, 0),   // Large Healing Potion +0 x100
            this.ItemHelper.CreatePotion(11, 3, 100, 0),  // Large Healing Potion +0 x100
            this.ItemHelper.CreatePotion(19, 3, 100, 1),  // Large Healing Potion +1 x100
            this.ItemHelper.CreatePotion(23, 3, 100, 1),  // Large Healing Potion +1 x100

            this.ItemHelper.CreatePotion(4, 4, 100, 0),   // Small Mana Potion +0 x100
            this.ItemHelper.CreatePotion(12, 4, 100, 0),  // Small Mana Potion +0 x100

            this.ItemHelper.CreatePotion(5, 5, 100, 0),   // Medium Mana Potion +0 x100
            this.ItemHelper.CreatePotion(13, 5, 100, 0),  // Medium Mana Potion +0 x100

            this.ItemHelper.CreatePotion(6, 6, 100, 0),   // Large Mana Potion +0 x100
            this.ItemHelper.CreatePotion(14, 6, 100, 0),  // Large Mana Potion +0 x100

            this.ItemHelper.CreatePotion(7, 8, 100, 0),   // Antidote +0 x100
            this.ItemHelper.CreatePotion(15, 8, 100, 0),  // Antidote +0 x100

            this.ItemHelper.CreateWeapon(24, ItemGroups.Bows, 7, 0, 0, false, false, null), // Bolt
            this.ItemHelper.CreateWeapon(25, ItemGroups.Bows, 7, 1, 0, false, false, null), // Bolt +1
            this.ItemHelper.CreateWeapon(26, ItemGroups.Bows, 7, 2, 0, false, false, null), // Bolt +2

            this.ItemHelper.CreateWeapon(27, ItemGroups.Bows, 15, 0, 0, false, false, null), // Arrow
            this.ItemHelper.CreateWeapon(28, ItemGroups.Bows, 15, 1, 0, false, false, null), // Arrow +1
            this.ItemHelper.CreateWeapon(29, ItemGroups.Bows, 15, 2, 0, false, false, null), // Arrow +2

            //// TODO: insert Archer and Spearman

            this.ItemHelper.CreateItem(32, 10, 14, 1, 0), // Town Portal Scroll
            this.ItemHelper.CreateItem(33, 29, 13, 1, 0), // Armor of Guardsman
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <inheritdoc />
    protected override ItemStorage CreateWanderingMerchant(short number)
    {
        List<Item> itemList = new ()
        {
            this.ItemHelper.CreateSetItem(0, 5, ItemGroups.Helm, null, 0, 1, true),     // Leather Helm     +0+4+L
            this.ItemHelper.CreateSetItem(16, 5, ItemGroups.Armor, null, 0, 1, true),    // Leather Armor    +0+4+L
            this.ItemHelper.CreateSetItem(40, 5, ItemGroups.Pants, null, 0, 1, true),    // Leather Pants    +0+4+L
            this.ItemHelper.CreateSetItem(56, 5, ItemGroups.Boots, null, 0, 1, true),   // Leather Boots    +0+4+L
            this.ItemHelper.CreateSetItem(72, 5, ItemGroups.Gloves, null, 0, 1, true),   // Leather Gloves   +0+4+L

            this.ItemHelper.CreateSetItem(2, 0, ItemGroups.Helm, null, 2, 1, true),     // Bronze Helm    +2+4+L
            this.ItemHelper.CreateSetItem(18, 0, ItemGroups.Armor, null, 2, 1, true),    // Bronze Armor   +2+4+L
            this.ItemHelper.CreateSetItem(34, 0, ItemGroups.Pants, null, 2, 1, true),    // Bronze Pants   +2+4+L
            this.ItemHelper.CreateSetItem(50, 0, ItemGroups.Boots, null, 2, 1, true),   // Bronze Boots   +2+4+L
            this.ItemHelper.CreateSetItem(66, 0, ItemGroups.Gloves, null, 2, 1, true),   // Bronze Gloves  +2+4+L

            this.ItemHelper.CreateSetItem(4, 6, ItemGroups.Helm, null, 2, 1, true),     // Scale Helm      +2+4+L
            this.ItemHelper.CreateSetItem(20, 6, ItemGroups.Armor, null, 2, 1, true),    // Scale Armor     +2+4+L
            this.ItemHelper.CreateSetItem(36, 6, ItemGroups.Pants, null, 2, 1, true),    // Scale Pants     +2+4+L
            this.ItemHelper.CreateSetItem(52, 6, ItemGroups.Boots, null, 2, 1, true),   // Scale Boots     +2+4+L
            this.ItemHelper.CreateSetItem(68, 6, ItemGroups.Gloves, null, 2, 1, true),   // Scale Gloves    +2+4+L
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <inheritdoc />
    protected override ItemStorage CreateHanzoTheBlacksmith(short number)
    {
        List<Item> itemList = new ()
        {
            // Shields (+0 to +5)
            this.ItemHelper.CreateShield(0, 0, false, null, 0, 1, true),   // Small Shield     +0+4+L
            this.ItemHelper.CreateShield(1, 0, false, null, 1, 1, true),   // Small Shield     +1+4+L
            this.ItemHelper.CreateShield(2, 4, true, null, 1, 1, true),    // Buckler          +1+4+L+S
            this.ItemHelper.CreateShield(3, 4, true, null, 2, 1, true),    // Buckler          +2+4+L+S
            this.ItemHelper.CreateShield(4, 1, false, null, 2, 1, true),   // Horn Shield      +2+4+L
            this.ItemHelper.CreateShield(5, 1, false, null, 3, 1, true),   // Horn Shield      +3+4+L
            this.ItemHelper.CreateShield(6, 2, false, null, 3, 1, true),   // Kite Shield      +3+4+L
            this.ItemHelper.CreateShield(7, 2, false, null, 4, 2, true),   // Kite Shield      +4+5+L
            this.ItemHelper.CreateShield(8, 2, false, null, 5, 2, true),   // Kite Shield      +5+5+L
            this.ItemHelper.CreateShield(9, 6, true, null, 3, 1, true),    // Skull Shield     +3+4+L+S
            this.ItemHelper.CreateShield(10, 6, true, null, 4, 2, true),   // Skull Shield     +4+5+L+S
            this.ItemHelper.CreateShield(11, 6, true, null, 5, 2, true),   // Skull Shield     +5+5+L+S

            // Swords (+0 to +5)
            this.ItemHelper.CreateWeapon(48, ItemGroups.Swords, 1, 0, 1, true, false, null),   // Short Sword  +0+4+L
            this.ItemHelper.CreateWeapon(49, ItemGroups.Swords, 1, 1, 1, true, false, null),   // Short Sword  +1+4+L
            this.ItemHelper.CreateWeapon(50, ItemGroups.Swords, 2, 2, 1, true, false, null),   // Rapier       +2+4+L
            this.ItemHelper.CreateWeapon(51, ItemGroups.Swords, 2, 3, 1, true, true, null),    // Rapier       +3+4+L+S
            this.ItemHelper.CreateWeapon(52, ItemGroups.Swords, 0, 2, 1, true, false, null),   // Kris         +2+4+L
            this.ItemHelper.CreateWeapon(53, ItemGroups.Swords, 0, 3, 1, true, false, null),   // Kris         +3+4+L
            this.ItemHelper.CreateWeapon(54, ItemGroups.Swords, 4, 3, 1, true, true, null),    // Assassin     +3+4+L+S
            this.ItemHelper.CreateWeapon(55, ItemGroups.Swords, 4, 4, 2, true, true, null),    // Assassin     +4+5+L+S
            this.ItemHelper.CreateWeapon(56, ItemGroups.Swords, 4, 5, 2, true, true, null),    // Assassin     +5+5+L+S
            this.ItemHelper.CreateWeapon(57, ItemGroups.Swords, 6, 3, 1, true, true, null),    // Gladius      +3+4+L+S
            this.ItemHelper.CreateWeapon(58, ItemGroups.Swords, 6, 4, 2, true, true, null),    // Gladius      +4+5+L+S
            this.ItemHelper.CreateWeapon(59, ItemGroups.Swords, 6, 5, 2, true, true, null),    // Gladius      +5+5+L+S

            // Axes (+0 to +5)
            this.ItemHelper.CreateWeapon(60, ItemGroups.Axes, 1, 1, 1, true, false, null),     // Hand Axe     +1+4+L
            this.ItemHelper.CreateWeapon(61, ItemGroups.Axes, 1, 2, 1, true, false, null),     // Hand Axe     +2+4+L
            this.ItemHelper.CreateWeapon(62, ItemGroups.Axes, 2, 2, 1, true, false, null),     // Double Axe   +2+4+L
            this.ItemHelper.CreateWeapon(63, ItemGroups.Axes, 2, 3, 1, true, true, null),      // Double Axe   +3+4+L+S
            this.ItemHelper.CreateWeapon(64, ItemGroups.Axes, 3, 3, 1, true, true, null),      // Tomahawk     +3+4+L+S
            this.ItemHelper.CreateWeapon(65, ItemGroups.Axes, 3, 4, 2, true, true, null),      // Tomahawk     +4+5+L+S
            this.ItemHelper.CreateWeapon(66, ItemGroups.Axes, 3, 5, 2, true, true, null),      // Tomahawk     +5+5+L+S

            // Maces (+0 to +5)
            this.ItemHelper.CreateWeapon(67, ItemGroups.Scepters, 0, 0, 1, true, false, null), // Mace         +0+4+L
            this.ItemHelper.CreateWeapon(68, ItemGroups.Scepters, 0, 1, 1, true, false, null), // Mace         +1+4+L
            this.ItemHelper.CreateWeapon(69, ItemGroups.Scepters, 0, 2, 1, true, false, null), // Mace         +2+4+L
            this.ItemHelper.CreateWeapon(70, ItemGroups.Scepters, 1, 3, 1, true, true, null),  // Morning Star +3+4+L+S
            this.ItemHelper.CreateWeapon(71, ItemGroups.Scepters, 1, 4, 2, true, true, null),  // Morning Star +4+5+L+S
            this.ItemHelper.CreateWeapon(72, ItemGroups.Scepters, 1, 5, 2, true, true, null),  // Morning Star +5+5+L+S

            // Dark Knight Armor Sets (Bronze +0 to +5)
            this.ItemHelper.CreateSetItem(80, 0, ItemGroups.Helm, null, 0, 1, true),   // Bronze Helm +0+4+L
            this.ItemHelper.CreateSetItem(81, 0, ItemGroups.Helm, null, 1, 1, true),   // Bronze Helm +1+4+L
            this.ItemHelper.CreateSetItem(82, 0, ItemGroups.Helm, null, 2, 1, true),   // Bronze Helm +2+4+L
            this.ItemHelper.CreateSetItem(83, 0, ItemGroups.Helm, null, 3, 1, true),   // Bronze Helm +3+4+L
            this.ItemHelper.CreateSetItem(84, 0, ItemGroups.Helm, null, 4, 2, true),   // Bronze Helm +4+5+L
            this.ItemHelper.CreateSetItem(85, 0, ItemGroups.Helm, null, 5, 2, true),   // Bronze Helm +5+5+L

            this.ItemHelper.CreateSetItem(86, 0, ItemGroups.Armor, null, 0, 1, true),  // Bronze Armor +0+4+L
            this.ItemHelper.CreateSetItem(87, 0, ItemGroups.Armor, null, 1, 1, true),  // Bronze Armor +1+4+L
            this.ItemHelper.CreateSetItem(88, 0, ItemGroups.Armor, null, 2, 1, true),  // Bronze Armor +2+4+L
            this.ItemHelper.CreateSetItem(89, 0, ItemGroups.Armor, null, 3, 1, true),  // Bronze Armor +3+4+L
            this.ItemHelper.CreateSetItem(90, 0, ItemGroups.Armor, null, 4, 2, true),  // Bronze Armor +4+5+L
            this.ItemHelper.CreateSetItem(91, 0, ItemGroups.Armor, null, 5, 2, true),  // Bronze Armor +5+5+L

            // Dark Knight Armor Sets (Scale +2 to +5)
            this.ItemHelper.CreateSetItem(92, 6, ItemGroups.Helm, null, 2, 1, true),   // Scale Helm +2+4+L
            this.ItemHelper.CreateSetItem(93, 6, ItemGroups.Helm, null, 3, 1, true),   // Scale Helm +3+4+L
            this.ItemHelper.CreateSetItem(94, 6, ItemGroups.Helm, null, 4, 2, true),   // Scale Helm +4+5+L
            this.ItemHelper.CreateSetItem(95, 6, ItemGroups.Helm, null, 5, 2, true),   // Scale Helm +5+5+L

            this.ItemHelper.CreateSetItem(96, 6, ItemGroups.Armor, null, 2, 1, true),  // Scale Armor +2+4+L
            this.ItemHelper.CreateSetItem(97, 6, ItemGroups.Armor, null, 3, 1, true),  // Scale Armor +3+4+L
            this.ItemHelper.CreateSetItem(98, 6, ItemGroups.Armor, null, 4, 2, true),  // Scale Armor +4+5+L
            this.ItemHelper.CreateSetItem(99, 6, ItemGroups.Armor, null, 5, 2, true),  // Scale Armor +5+5+L
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <inheritdoc />
    protected override ItemStorage CreatePasiTheMageStore(short number)
    {
        List<Item> itemList = new ()
        {
            // Basic Magic Scrolls (Level 0-10)
            this.ItemHelper.CreateScroll(0, 0),   // Scroll of Poison
            this.ItemHelper.CreateScroll(1, 1),   // Scroll of Meteorite
            this.ItemHelper.CreateScroll(2, 2),   // Scroll of Lightning
            this.ItemHelper.CreateScroll(3, 3),   // Scroll of Fire Ball
            this.ItemHelper.CreateScroll(4, 4),   // Scroll of Flame
            this.ItemHelper.CreateScroll(5, 5),   // Scroll of Teleport
            this.ItemHelper.CreateScroll(6, 6),   // Scroll of Ice
            this.ItemHelper.CreateScroll(7, 7),   // Scroll of Twister
            this.ItemHelper.CreateScroll(8, 8),   // Scroll of Evil Spirit
            this.ItemHelper.CreateScroll(9, 9),   // Scroll of Hellfire
            this.ItemHelper.CreateScroll(10, 10), // Scroll of Power Wave

            // Advanced Magic Scrolls (Level 11-15)
            this.ItemHelper.CreateScroll(11, 11), // Scroll of Aqua Beam
            this.ItemHelper.CreateScroll(12, 12), // Scroll of Cometfall
            this.ItemHelper.CreateScroll(13, 13), // Scroll of Inferno
            this.ItemHelper.CreateScroll(14, 14), // Scroll of Teleport Ally
            this.ItemHelper.CreateScroll(15, 15), // Scroll of Soul Barrier

            // Season 6 Advanced Scrolls (Level 38-40)
            this.ItemHelper.CreateScroll(16, 16), // Scroll of Decay
            this.ItemHelper.CreateScroll(17, 17), // Scroll of Ice Storm
            this.ItemHelper.CreateScroll(18, 18), // Scroll of Nova

            // Elf Parchments (Level 215+)
            this.ItemHelper.CreateScroll(19, 19), // Chain Lightning Parchment
            this.ItemHelper.CreateScroll(20, 20), // Drain Life Parchment
            this.ItemHelper.CreateScroll(21, 21), // Lightning Shock Parchment

            // Dark Knight Parchments (Level 217+)
            this.ItemHelper.CreateScroll(22, 22), // Damage Reflection Parchment
            this.ItemHelper.CreateScroll(23, 23), // Berserker Parchment
            this.ItemHelper.CreateScroll(24, 24), // Sleep Parchment

            // Summoner Parchments (Level 221-222)
            this.ItemHelper.CreateScroll(25, 26), // Weakness Parchment (Item 25 doesn't exist)
            this.ItemHelper.CreateScroll(26, 27), // Innovation Parchment

            // Season 6 Class Evolution Scrolls
            this.ItemHelper.CreateScroll(27, 28), // Scroll of Wizardry Enhance
            this.ItemHelper.CreateScroll(28, 29), // Scroll of Gigantic Storm

            // Rage Fighter Parchments (Level 262-268)
            this.ItemHelper.CreateScroll(29, 30), // Chain Drive Parchment
            this.ItemHelper.CreateScroll(30, 31), // Dark Side Parchment
            this.ItemHelper.CreateScroll(31, 32), // Dragon Roar Parchment
            this.ItemHelper.CreateScroll(32, 33), // Dragon Slasher Parchment
            this.ItemHelper.CreateScroll(33, 34), // Ignore Defense Parchment
            this.ItemHelper.CreateScroll(34, 35), // Increase Health Parchment
            this.ItemHelper.CreateScroll(35, 36), // Increase Block Parchment
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <inheritdoc />
    protected override ItemStorage CreateElfLalaStore(short number)
    {
        List<Item> itemList = new ()
        {
            // Light Elf Armor
            this.ItemHelper.CreateSetItem(32, 10, ItemGroups.Helm, null, 1, 1, true),    // Vine Helm +1+4+L
            this.ItemHelper.CreateSetItem(34, 10, ItemGroups.Armor, null, 1, 1, true),    // Vine Armor +1+4+L
            this.ItemHelper.CreateSetItem(36, 10, ItemGroups.Pants, null, 1, 1, true),    // Vine Pants +1+4+L
            this.ItemHelper.CreateSetItem(38, 10, ItemGroups.Gloves, null, 1, 1, true),    // Vine Gloves +1+4+L
            this.ItemHelper.CreateSetItem(48, 10, ItemGroups.Boots, null, 1, 1, true),    // Vine Boots +1+4+L

            this.ItemHelper.CreateSetItem(50, 11, ItemGroups.Helm, null, 2, 1, true),    // Silk Helm +2+4+L
            this.ItemHelper.CreateSetItem(52, 11, ItemGroups.Armor, null, 2, 1, true),    // Silk Armor +2+4+L
            this.ItemHelper.CreateSetItem(54, 11, ItemGroups.Pants, null, 2, 1, true),    // Silk Pants +2+4+L
            this.ItemHelper.CreateSetItem(64, 11, ItemGroups.Gloves, null, 2, 1, true),    // Silk Gloves +2+4+L
            this.ItemHelper.CreateSetItem(66, 11, ItemGroups.Boots, null, 2, 1, true),    // Silk Boots +2+4+L

            this.ItemHelper.CreateSetItem(68, 12, ItemGroups.Helm, null, 3, 1, true),    // Wind Helm +3+4+L
            this.ItemHelper.CreateSetItem(70, 12, ItemGroups.Armor, null, 3, 1, true),    // Wind Armor +3+4+L
            this.ItemHelper.CreateSetItem(80, 12, ItemGroups.Pants, null, 3, 1, true),    // Wind Pants +3+4+L
            this.ItemHelper.CreateSetItem(82, 12, ItemGroups.Gloves, null, 3, 1, true),    // Wind Gloves +3+4+L
            this.ItemHelper.CreateSetItem(84, 12, ItemGroups.Boots, null, 3, 1, true),    // Wind Boots +3+4+L

            // Wind Set (+4 to +7) for high-level progression
            this.ItemHelper.CreateSetItem(86, 12, ItemGroups.Helm, null, 4, 2, true),    // Wind Helm +4+5+L
            this.ItemHelper.CreateSetItem(87, 12, ItemGroups.Helm, null, 5, 2, true),    // Wind Helm +5+5+L
            this.ItemHelper.CreateSetItem(88, 12, ItemGroups.Helm, null, 6, 2, true),    // Wind Helm +6+5+L
            this.ItemHelper.CreateSetItem(89, 12, ItemGroups.Helm, null, 7, 2, true),    // Wind Helm +7+5+L

            this.ItemHelper.CreateSetItem(90, 12, ItemGroups.Armor, null, 4, 2, true),   // Wind Armor +4+5+L
            this.ItemHelper.CreateSetItem(91, 12, ItemGroups.Armor, null, 5, 2, true),   // Wind Armor +5+5+L
            this.ItemHelper.CreateSetItem(92, 12, ItemGroups.Armor, null, 6, 2, true),   // Wind Armor +6+5+L
            this.ItemHelper.CreateSetItem(93, 12, ItemGroups.Armor, null, 7, 2, true),   // Wind Armor +7+5+L

            // Bows and Arrows
            this.ItemHelper.CreateWeapon(97, ItemGroups.Bows, 7, 0, 0, false, false, null), // Bolt +0
            this.ItemHelper.CreateWeapon(98, ItemGroups.Bows, 7, 1, 0, false, false, null), // Bolt +1
            this.ItemHelper.CreateWeapon(99, ItemGroups.Bows, 7, 2, 0, false, false, null), // Bolt +2
            this.ItemHelper.CreateWeapon(100, ItemGroups.Bows, 7, 3, 0, false, false, null), // Bolt +3
            this.ItemHelper.CreateWeapon(105, ItemGroups.Bows, 7, 4, 1, true, false, null), // Bolt +4+4+L
            this.ItemHelper.CreateWeapon(106, ItemGroups.Bows, 7, 5, 2, true, false, null), // Bolt +5+5+L
            this.ItemHelper.CreateWeapon(107, ItemGroups.Bows, 7, 6, 2, true, false, null), // Bolt +6+5+L
            this.ItemHelper.CreateWeapon(108, ItemGroups.Bows, 7, 7, 2, true, false, null), // Bolt +7+5+L

            this.ItemHelper.CreateWeapon(109, ItemGroups.Bows, 15, 0, 0, false, false, null), // Arrow +0
            this.ItemHelper.CreateWeapon(110, ItemGroups.Bows, 15, 1, 0, false, false, null), // Arrow +1
            this.ItemHelper.CreateWeapon(111, ItemGroups.Bows, 15, 2, 0, false, false, null), // Arrow +2
            this.ItemHelper.CreateWeapon(112, ItemGroups.Bows, 15, 3, 0, false, false, null), // Arrow +3
            this.ItemHelper.CreateWeapon(113, ItemGroups.Bows, 15, 4, 1, true, false, null), // Arrow +4+4+L
            this.ItemHelper.CreateWeapon(114, ItemGroups.Bows, 15, 5, 2, true, false, null), // Arrow +5+5+L
            this.ItemHelper.CreateWeapon(115, ItemGroups.Bows, 15, 6, 2, true, false, null), // Arrow +6+5+L
            this.ItemHelper.CreateWeapon(116, ItemGroups.Bows, 15, 7, 2, true, false, null), // Arrow +7+5+L

            // Crossbows
            this.ItemHelper.CreateWeapon(117, ItemGroups.Bows, 13, 0, 1, true, true, null), // Bluewing Crossbow +0+4+L+S
            this.ItemHelper.CreateWeapon(118, ItemGroups.Bows, 13, 1, 1, true, true, null), // Bluewing Crossbow +1+4+L+S
            this.ItemHelper.CreateWeapon(119, ItemGroups.Bows, 13, 2, 1, true, true, null), // Bluewing Crossbow +2+4+L+S
            this.ItemHelper.CreateWeapon(120, ItemGroups.Bows, 13, 3, 1, true, true, null), // Bluewing Crossbow +3+4+L+S
            this.ItemHelper.CreateWeapon(121, ItemGroups.Bows, 13, 4, 2, true, true, null), // Bluewing Crossbow +4+5+L+S
            this.ItemHelper.CreateWeapon(122, ItemGroups.Bows, 13, 5, 2, true, true, null), // Bluewing Crossbow +5+5+L+S
            this.ItemHelper.CreateWeapon(123, ItemGroups.Bows, 13, 6, 2, true, true, null), // Bluewing Crossbow +6+5+L+S
            this.ItemHelper.CreateWeapon(124, ItemGroups.Bows, 13, 7, 2, true, true, null), // Bluewing Crossbow +7+5+L+S
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <inheritdoc />
    protected override ItemStorage CreateIzabelTheWizardStore(short number)
    {
        List<Item> itemList = new ()
        {
            // Advanced Magic Scrolls
            this.ItemHelper.CreateScroll(0, 4),  // Scroll of Flame
            this.ItemHelper.CreateScroll(1, 7),  // Scroll of Twister
            this.ItemHelper.CreateScroll(2, 8),  // Scroll of Blaze
            this.ItemHelper.CreateScroll(3, 9),  // Scroll of Nova
            this.ItemHelper.CreateScroll(4, 9),  // Scroll of Evil Spirit
            this.ItemHelper.CreateScroll(5, 10), // Scroll of Hellfire

            // Legendary Equipment Set (+0 to +7)
            this.ItemHelper.CreateSetItem(6, 3, ItemGroups.Helm, null, 0, 1, true), // Legendary Helm +0+4+L
            this.ItemHelper.CreateSetItem(7, 3, ItemGroups.Helm, null, 1, 1, true), // Legendary Helm +1+4+L
            this.ItemHelper.CreateSetItem(8, 3, ItemGroups.Helm, null, 2, 1, true), // Legendary Helm +2+4+L
            this.ItemHelper.CreateSetItem(9, 3, ItemGroups.Helm, null, 3, 1, true), // Legendary Helm +3+4+L
            this.ItemHelper.CreateSetItem(10, 3, ItemGroups.Helm, null, 4, 2, true), // Legendary Helm +4+5+L
            this.ItemHelper.CreateSetItem(11, 3, ItemGroups.Helm, null, 5, 2, true), // Legendary Helm +5+5+L
            this.ItemHelper.CreateSetItem(12, 3, ItemGroups.Helm, null, 6, 2, true), // Legendary Helm +6+5+L
            this.ItemHelper.CreateSetItem(13, 3, ItemGroups.Helm, null, 7, 2, true), // Legendary Helm +7+5+L

            this.ItemHelper.CreateSetItem(14, 3, ItemGroups.Armor, null, 0, 1, true), // Legendary Armor +0+4+L
            this.ItemHelper.CreateSetItem(15, 3, ItemGroups.Armor, null, 1, 1, true), // Legendary Armor +1+4+L
            this.ItemHelper.CreateSetItem(16, 3, ItemGroups.Armor, null, 2, 1, true), // Legendary Armor +2+4+L
            this.ItemHelper.CreateSetItem(17, 3, ItemGroups.Armor, null, 3, 1, true), // Legendary Armor +3+4+L
            this.ItemHelper.CreateSetItem(18, 3, ItemGroups.Armor, null, 4, 2, true), // Legendary Armor +4+5+L
            this.ItemHelper.CreateSetItem(19, 3, ItemGroups.Armor, null, 5, 2, true), // Legendary Armor +5+5+L
            this.ItemHelper.CreateSetItem(20, 3, ItemGroups.Armor, null, 6, 2, true), // Legendary Armor +6+5+L
            this.ItemHelper.CreateSetItem(21, 3, ItemGroups.Armor, null, 7, 2, true), // Legendary Armor +7+5+L

            // Staffs for Wizards
            this.ItemHelper.CreateWeapon(22, ItemGroups.Staff, 4, 0, 1, true, false, null), // Gordon Staff +0+4+L
            this.ItemHelper.CreateWeapon(23, ItemGroups.Staff, 4, 1, 1, true, false, null), // Gordon Staff +1+4+L
            this.ItemHelper.CreateWeapon(24, ItemGroups.Staff, 4, 2, 1, true, false, null), // Gordon Staff +2+4+L
            this.ItemHelper.CreateWeapon(25, ItemGroups.Staff, 4, 3, 1, true, false, null), // Gordon Staff +3+4+L
            this.ItemHelper.CreateWeapon(26, ItemGroups.Staff, 4, 4, 2, true, true, null), // Gordon Staff +4+5+L+S
            this.ItemHelper.CreateWeapon(27, ItemGroups.Staff, 4, 5, 2, true, true, null), // Gordon Staff +5+5+L+S
            this.ItemHelper.CreateWeapon(28, ItemGroups.Staff, 4, 6, 2, true, true, null), // Gordon Staff +6+5+L+S
            this.ItemHelper.CreateWeapon(29, ItemGroups.Staff, 4, 7, 2, true, true, null), // Gordon Staff +7+5+L+S
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <inheritdoc />
    protected override ItemStorage CreateEoTheCraftsmanStore(short number)
    {
        List<Item> itemList = new ()
        {
            // Spirit Set (+0 to +7)
            this.ItemHelper.CreateSetItem(0, 13, ItemGroups.Helm, null, 0, 1, true), // Spirit Helm +0+Luck+4
            this.ItemHelper.CreateSetItem(1, 13, ItemGroups.Helm, null, 1, 1, true), // Spirit Helm +1+Luck+4
            this.ItemHelper.CreateSetItem(2, 13, ItemGroups.Helm, null, 2, 1, true), // Spirit Helm +2+Luck+4
            this.ItemHelper.CreateSetItem(3, 13, ItemGroups.Helm, null, 3, 1, true), // Spirit Helm +3+Luck+4
            this.ItemHelper.CreateSetItem(4, 13, ItemGroups.Helm, null, 4, 2, true), // Spirit Helm +4+5+L
            this.ItemHelper.CreateSetItem(5, 13, ItemGroups.Helm, null, 5, 2, true), // Spirit Helm +5+5+L
            this.ItemHelper.CreateSetItem(6, 13, ItemGroups.Helm, null, 6, 2, true), // Spirit Helm +6+5+L
            this.ItemHelper.CreateSetItem(7, 13, ItemGroups.Helm, null, 7, 2, true), // Spirit Helm +7+5+L

            this.ItemHelper.CreateSetItem(8, 13, ItemGroups.Armor, null, 0, 1, true), // Spirit Armor +0+Luck+4
            this.ItemHelper.CreateSetItem(9, 13, ItemGroups.Armor, null, 1, 1, true), // Spirit Armor +1+Luck+4
            this.ItemHelper.CreateSetItem(10, 13, ItemGroups.Armor, null, 2, 1, true), // Spirit Armor +2+Luck+4
            this.ItemHelper.CreateSetItem(11, 13, ItemGroups.Armor, null, 3, 1, true), // Spirit Armor +3+Luck+4
            this.ItemHelper.CreateSetItem(12, 13, ItemGroups.Armor, null, 4, 2, true), // Spirit Armor +4+5+L
            this.ItemHelper.CreateSetItem(13, 13, ItemGroups.Armor, null, 5, 2, true), // Spirit Armor +5+5+L
            this.ItemHelper.CreateSetItem(14, 13, ItemGroups.Armor, null, 6, 2, true), // Spirit Armor +6+5+L
            this.ItemHelper.CreateSetItem(15, 13, ItemGroups.Armor, null, 7, 2, true), // Spirit Armor +7+5+L

            // Guardian Set (+0 to +7)
            this.ItemHelper.CreateSetItem(16, 14, ItemGroups.Helm, null, 0, 1, true), // Guardian Helm +0+Luck+4
            this.ItemHelper.CreateSetItem(17, 14, ItemGroups.Helm, null, 1, 1, true), // Guardian Helm +1+Luck+4
            this.ItemHelper.CreateSetItem(18, 14, ItemGroups.Helm, null, 2, 1, true), // Guardian Helm +2+Luck+4
            this.ItemHelper.CreateSetItem(19, 14, ItemGroups.Helm, null, 3, 1, true), // Guardian Helm +3+Luck+4
            this.ItemHelper.CreateSetItem(20, 14, ItemGroups.Helm, null, 4, 2, true), // Guardian Helm +4+5+L
            this.ItemHelper.CreateSetItem(21, 14, ItemGroups.Helm, null, 5, 2, true), // Guardian Helm +5+5+L
            this.ItemHelper.CreateSetItem(22, 14, ItemGroups.Helm, null, 6, 2, true), // Guardian Helm +6+5+L
            this.ItemHelper.CreateSetItem(23, 14, ItemGroups.Helm, null, 7, 2, true), // Guardian Helm +7+5+L

            this.ItemHelper.CreateSetItem(24, 14, ItemGroups.Armor, null, 0, 1, true), // Guardian Armor +0+Luck+4
            this.ItemHelper.CreateSetItem(25, 14, ItemGroups.Armor, null, 1, 1, true), // Guardian Armor +1+Luck+4
            this.ItemHelper.CreateSetItem(26, 14, ItemGroups.Armor, null, 2, 1, true), // Guardian Armor +2+Luck+4
            this.ItemHelper.CreateSetItem(27, 14, ItemGroups.Armor, null, 3, 1, true), // Guardian Armor +3+Luck+4
            this.ItemHelper.CreateSetItem(28, 14, ItemGroups.Armor, null, 4, 2, true), // Guardian Armor +4+5+L
            this.ItemHelper.CreateSetItem(29, 14, ItemGroups.Armor, null, 5, 2, true), // Guardian Armor +5+5+L
            this.ItemHelper.CreateSetItem(30, 14, ItemGroups.Armor, null, 6, 2, true), // Guardian Armor +6+5+L
            this.ItemHelper.CreateSetItem(31, 14, ItemGroups.Armor, null, 7, 2, true), // Guardian Armor +7+5+L

            // Crossbows for Elf
            this.ItemHelper.CreateWeapon(32, ItemGroups.Bows, 8, 0, 1, true, true, null), // Crossbow +0+Skill+Luck+4
            this.ItemHelper.CreateWeapon(33, ItemGroups.Bows, 8, 1, 1, true, true, null), // Crossbow +1+Skill+Luck+4
            this.ItemHelper.CreateWeapon(34, ItemGroups.Bows, 8, 2, 1, true, true, null), // Crossbow +2+Skill+Luck+4
            this.ItemHelper.CreateWeapon(35, ItemGroups.Bows, 8, 3, 1, true, true, null), // Crossbow +3+Skill+Luck+4
            this.ItemHelper.CreateWeapon(36, ItemGroups.Bows, 8, 4, 2, true, true, null), // Crossbow +4+5+L+S
            this.ItemHelper.CreateWeapon(37, ItemGroups.Bows, 8, 5, 2, true, true, null), // Crossbow +5+5+L+S
            this.ItemHelper.CreateWeapon(38, ItemGroups.Bows, 8, 6, 2, true, true, null), // Crossbow +6+5+L+S
            this.ItemHelper.CreateWeapon(39, ItemGroups.Bows, 8, 7, 2, true, true, null), // Crossbow +7+5+L+S

            this.ItemHelper.CreateWeapon(40, ItemGroups.Bows, 9, 0, 1, true, true, null), // Golden Crossbow +0+Skill+Luck+4
            this.ItemHelper.CreateWeapon(41, ItemGroups.Bows, 9, 1, 1, true, true, null), // Golden Crossbow +1+Skill+Luck+4
            this.ItemHelper.CreateWeapon(42, ItemGroups.Bows, 9, 2, 1, true, true, null), // Golden Crossbow +2+Skill+Luck+4
            this.ItemHelper.CreateWeapon(43, ItemGroups.Bows, 9, 3, 1, true, true, null), // Golden Crossbow +3+Skill+Luck+4
            this.ItemHelper.CreateWeapon(44, ItemGroups.Bows, 9, 4, 2, true, true, null), // Golden Crossbow +4+5+L+S
            this.ItemHelper.CreateWeapon(45, ItemGroups.Bows, 9, 5, 2, true, true, null), // Golden Crossbow +5+5+L+S
            this.ItemHelper.CreateWeapon(46, ItemGroups.Bows, 9, 6, 2, true, true, null), // Golden Crossbow +6+5+L+S
            this.ItemHelper.CreateWeapon(47, ItemGroups.Bows, 9, 7, 2, true, true, null), // Golden Crossbow +7+5+L+S

            this.ItemHelper.CreateShield(48, 3, false, null, 3, 2, true), // Elven Shield +3+Luck+5
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <inheritdoc />
    protected override ItemStorage CreateZiennaStore(short number)
    {
        List<Item> itemList = new ()
        {
            // Dragon Set (+0 to +7)
            this.ItemHelper.CreateSetItem(0, 1, ItemGroups.Helm, null, 0, 1, true), // Dragon Helm +0+Luck+4
            this.ItemHelper.CreateSetItem(1, 1, ItemGroups.Helm, null, 1, 1, true), // Dragon Helm +1+Luck+4
            this.ItemHelper.CreateSetItem(2, 1, ItemGroups.Helm, null, 2, 1, true), // Dragon Helm +2+Luck+4
            this.ItemHelper.CreateSetItem(3, 1, ItemGroups.Helm, null, 3, 1, true), // Dragon Helm +3+Luck+4
            this.ItemHelper.CreateSetItem(4, 1, ItemGroups.Helm, null, 4, 2, true), // Dragon Helm +4+5+L
            this.ItemHelper.CreateSetItem(5, 1, ItemGroups.Helm, null, 5, 2, true), // Dragon Helm +5+5+L
            this.ItemHelper.CreateSetItem(6, 1, ItemGroups.Helm, null, 6, 2, true), // Dragon Helm +6+5+L
            this.ItemHelper.CreateSetItem(7, 1, ItemGroups.Helm, null, 7, 2, true), // Dragon Helm +7+5+L

            this.ItemHelper.CreateSetItem(8, 1, ItemGroups.Armor, null, 0, 1, true), // Dragon Armor +0+Luck+4
            this.ItemHelper.CreateSetItem(9, 1, ItemGroups.Armor, null, 1, 1, true), // Dragon Armor +1+Luck+4
            this.ItemHelper.CreateSetItem(10, 1, ItemGroups.Armor, null, 2, 1, true), // Dragon Armor +2+Luck+4
            this.ItemHelper.CreateSetItem(11, 1, ItemGroups.Armor, null, 3, 1, true), // Dragon Armor +3+Luck+4
            this.ItemHelper.CreateSetItem(12, 1, ItemGroups.Armor, null, 4, 2, true), // Dragon Armor +4+5+L
            this.ItemHelper.CreateSetItem(13, 1, ItemGroups.Armor, null, 5, 2, true), // Dragon Armor +5+5+L
            this.ItemHelper.CreateSetItem(14, 1, ItemGroups.Armor, null, 6, 2, true), // Dragon Armor +6+5+L
            this.ItemHelper.CreateSetItem(15, 1, ItemGroups.Armor, null, 7, 2, true), // Dragon Armor +7+5+L

            // Swords for Dark Knight
            this.ItemHelper.CreateWeapon(16, ItemGroups.Swords, 9, 0, 1, true, true, null), // Sword of Salamander +0+Skill+Luck+4
            this.ItemHelper.CreateWeapon(17, ItemGroups.Swords, 9, 1, 1, true, true, null), // Sword of Salamander +1+Skill+Luck+4
            this.ItemHelper.CreateWeapon(18, ItemGroups.Swords, 9, 2, 1, true, true, null), // Sword of Salamander +2+Skill+Luck+4
            this.ItemHelper.CreateWeapon(19, ItemGroups.Swords, 9, 3, 1, true, true, null), // Sword of Salamander +3+Skill+Luck+4
            this.ItemHelper.CreateWeapon(20, ItemGroups.Swords, 9, 4, 2, true, true, null), // Sword of Salamander +4+5+L+S
            this.ItemHelper.CreateWeapon(21, ItemGroups.Swords, 9, 5, 2, true, true, null), // Sword of Salamander +5+5+L+S
            this.ItemHelper.CreateWeapon(22, ItemGroups.Swords, 9, 6, 2, true, true, null), // Sword of Salamander +6+5+L+S
            this.ItemHelper.CreateWeapon(23, ItemGroups.Swords, 9, 7, 2, true, true, null), // Sword of Salamander +7+5+L+S

            this.ItemHelper.CreateWeapon(24, ItemGroups.Swords, 11, 0, 1, true, true, null), // Legendary Sword +0+Skill+Luck+4
            this.ItemHelper.CreateWeapon(25, ItemGroups.Swords, 11, 1, 1, true, true, null), // Legendary Sword +1+Skill+Luck+4
            this.ItemHelper.CreateWeapon(26, ItemGroups.Swords, 11, 2, 1, true, true, null), // Legendary Sword +2+Skill+Luck+4
            this.ItemHelper.CreateWeapon(27, ItemGroups.Swords, 11, 3, 1, true, true, null), // Legendary Sword +3+Skill+Luck+4
            this.ItemHelper.CreateWeapon(28, ItemGroups.Swords, 11, 4, 2, true, true, null), // Legendary Sword +4+5+L+S
            this.ItemHelper.CreateWeapon(29, ItemGroups.Swords, 11, 5, 2, true, true, null), // Legendary Sword +5+5+L+S
            this.ItemHelper.CreateWeapon(30, ItemGroups.Swords, 11, 6, 2, true, true, null), // Legendary Sword +6+5+L+S
            this.ItemHelper.CreateWeapon(31, ItemGroups.Swords, 11, 7, 2, true, true, null), // Legendary Sword +7+5+L+S

            // Double Blades
            this.ItemHelper.CreateWeapon(32, ItemGroups.Swords, 13, 0, 1, true, true, null), // Double Blade +0+Skill+Luck+4
            this.ItemHelper.CreateWeapon(33, ItemGroups.Swords, 13, 1, 1, true, true, null), // Double Blade +1+Skill+Luck+4
            this.ItemHelper.CreateWeapon(34, ItemGroups.Swords, 13, 2, 1, true, true, null), // Double Blade +2+Skill+Luck+4
            this.ItemHelper.CreateWeapon(35, ItemGroups.Swords, 13, 3, 1, true, true, null), // Double Blade +3+Skill+Luck+4
            this.ItemHelper.CreateWeapon(36, ItemGroups.Swords, 13, 4, 2, true, true, null), // Double Blade +4+5+L+S
            this.ItemHelper.CreateWeapon(37, ItemGroups.Swords, 13, 5, 2, true, true, null), // Double Blade +5+5+L+S
            this.ItemHelper.CreateWeapon(38, ItemGroups.Swords, 13, 6, 2, true, true, null), // Double Blade +6+5+L+S
            this.ItemHelper.CreateWeapon(39, ItemGroups.Swords, 13, 7, 2, true, true, null), // Double Blade +7+5+L+S

            // Crossbows
            this.ItemHelper.CreateWeapon(40, ItemGroups.Bows, 12, 0, 1, true, true, null), // Serpent Crossbow +0+Skill+Luck+4
            this.ItemHelper.CreateWeapon(41, ItemGroups.Bows, 12, 1, 1, true, true, null), // Serpent Crossbow +1+Skill+Luck+4
            this.ItemHelper.CreateWeapon(42, ItemGroups.Bows, 12, 2, 1, true, true, null), // Serpent Crossbow +2+Skill+Luck+4
            this.ItemHelper.CreateWeapon(43, ItemGroups.Bows, 12, 3, 1, true, true, null), // Serpent Crossbow +3+Skill+Luck+4
            this.ItemHelper.CreateWeapon(44, ItemGroups.Bows, 12, 4, 2, true, true, null), // Serpent Crossbow +4+5+L+S
            this.ItemHelper.CreateWeapon(45, ItemGroups.Bows, 12, 5, 2, true, true, null), // Serpent Crossbow +5+5+L+S
            this.ItemHelper.CreateWeapon(46, ItemGroups.Bows, 12, 6, 2, true, true, null), // Serpent Crossbow +6+5+L+S
            this.ItemHelper.CreateWeapon(47, ItemGroups.Bows, 12, 7, 2, true, true, null), // Serpent Crossbow +7+5+L+S

            // Spears
            this.ItemHelper.CreateWeapon(48, ItemGroups.Spears, 10, 0, 1, true, true, null), // Dragon Spear +0+Skill+Luck+4
            this.ItemHelper.CreateWeapon(49, ItemGroups.Spears, 10, 1, 1, true, true, null), // Dragon Spear +1+Skill+Luck+4
            this.ItemHelper.CreateWeapon(50, ItemGroups.Spears, 10, 2, 1, true, true, null), // Dragon Spear +2+Skill+Luck+4
            this.ItemHelper.CreateWeapon(51, ItemGroups.Spears, 10, 3, 1, true, true, null), // Dragon Spear +3+Skill+Luck+4
            this.ItemHelper.CreateWeapon(52, ItemGroups.Spears, 10, 4, 2, true, true, null), // Dragon Spear +4+5+L+S
            this.ItemHelper.CreateWeapon(53, ItemGroups.Spears, 10, 5, 2, true, true, null), // Dragon Spear +5+5+L+S
            this.ItemHelper.CreateWeapon(54, ItemGroups.Spears, 10, 6, 2, true, true, null), // Dragon Spear +6+5+L+S
            this.ItemHelper.CreateWeapon(55, ItemGroups.Spears, 10, 7, 2, true, true, null), // Dragon Spear +7+5+L+S
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <inheritdoc />
    protected override ItemStorage CreateLumenTheBarmaidStore(short number)
    {
        List<Item> itemList = new ()
        {
            // Basic Consumables - Main focus of the bar
            this.ItemHelper.CreatePotion(0, 9, 100, 0), // Ale x100
            this.ItemHelper.CreatePotion(1, 1, 100, 0), // Small Healing Potion x100
            this.ItemHelper.CreatePotion(2, 2, 100, 0), // Medium Healing Potion x100
            this.ItemHelper.CreatePotion(3, 3, 100, 0), // Large Healing Potion x100
            this.ItemHelper.CreatePotion(4, 4, 100, 0), // Small Mana Potion x100
            this.ItemHelper.CreatePotion(5, 5, 100, 0), // Medium Mana Potion x100
            this.ItemHelper.CreatePotion(6, 6, 100, 0), // Large Mana Potion x100
            this.ItemHelper.CreatePotion(7, 7, 100, 0), // Antidote x100

            // Utility Items
            this.ItemHelper.CreateItem(8, 10, 14, 1, 0), // Town Portal Scroll

            // Event Items - Essential for progression
            this.ItemHelper.CreateItem(9, 16, 13, 1, 1), // Scroll of Archangel +1
            this.ItemHelper.CreateItem(10, 16, 13, 1, 2), // Scroll of Archangel +2
            this.ItemHelper.CreateItem(11, 16, 13, 1, 3), // Scroll of Archangel +3

            this.ItemHelper.CreateItem(12, 17, 13, 1, 1), // Blood Bone +1
            this.ItemHelper.CreateItem(13, 17, 13, 1, 2), // Blood Bone +2
            this.ItemHelper.CreateItem(14, 17, 13, 1, 3), // Blood Bone +3

            this.ItemHelper.CreateItem(15, 17, 14, 1, 1), // Devils Eye +1
            this.ItemHelper.CreateItem(16, 17, 14, 1, 2), // Devils Eye +2
            this.ItemHelper.CreateItem(17, 17, 14, 1, 3), // Devils Eye +3

            this.ItemHelper.CreateItem(18, 18, 14, 1, 1), // Devils Key +1
            this.ItemHelper.CreateItem(19, 18, 14, 1, 2), // Devils Key +2
            this.ItemHelper.CreateItem(20, 18, 14, 1, 3), // Devils Key +3

            // Class Evolution Item
            this.ItemHelper.CreateItem(21, 23, 14, 1, 0), // Scroll of Emperor (Class Change)
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <inheritdoc />
    protected override ItemStorage CreateCarenTheBarmaidStore(short number)
    {
        List<Item> itemList = new ()
        {
            this.ItemHelper.CreatePotion(0, 9, 1, 0), // Ale
            this.ItemHelper.CreateItem(1, 10, 14, 1, 0), // Town Portal Scroll
            this.ItemHelper.CreateItem(2, 16, 13, 1, 1), // Scroll of Archangel + 1
            this.ItemHelper.CreateItem(3, 16, 13, 1, 2), // Scroll of Archangel + 2
            this.ItemHelper.CreateItem(4, 17, 13, 1, 1), // Blood Bone + 1
            this.ItemHelper.CreateItem(5, 17, 13, 1, 2), // Blood Bone + 2
            this.ItemHelper.CreateItem(6, 17, 14, 1, 1), // Devils Eye + 1
            this.ItemHelper.CreateItem(7, 17, 14, 1, 2), // Devils Eye + 2
            this.ItemHelper.CreateItem(14, 18, 14, 1, 1), // Devils key + 1
            this.ItemHelper.CreateItem(15, 18, 14, 1, 2), // Devils key + 2
            this.ItemHelper.CreateItem(16, 29, 13, 1, 0), // Armor of Guardsman

            this.ItemHelper.CreatePotion(17, 1, 100, 0), // Small Healing Potion x100
            this.ItemHelper.CreatePotion(18, 2, 100, 0), // Medium Healing Potion x100
            this.ItemHelper.CreatePotion(19, 3, 100, 0), // Large Healing Potion x100
            this.ItemHelper.CreatePotion(20, 4, 100, 0), // Small Mana Potion x100
            this.ItemHelper.CreatePotion(21, 5, 100, 0), // Medium Mana Potion x100
            this.ItemHelper.CreatePotion(22, 6, 100, 0), // Large Mana Potion x100
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <summary>
    /// Creates the merchant store of 'Alex'.
    /// </summary>
    /// <returns>The created store.</returns>
    private ItemStorage CreateAlexStore(short number)
    {
        List<Item> itemList = new ()
        {
            this.ItemHelper.CreateWeapon(0, ItemGroups.Spears, 0, 3, 1, true, false, null), // Light Spear +3+Luck+4
            this.ItemHelper.CreateWeapon(2, ItemGroups.Spears, 1, 3, 1, true, false, null), // Spear +3+Luck+4
            this.ItemHelper.CreateWeapon(4, ItemGroups.Spears, 4, 3, 1, true, false, null), // Serpent Spear +3 + Luck + 4
            this.ItemHelper.CreateWeapon(6, ItemGroups.Spears, 6, 3, 1, true, true, null), // Halberd +3+Skill+Luck+4

            this.ItemHelper.CreateWeapon(32, ItemGroups.Spears, 4, 3, 1, true, true, null), // Serpent Spear +3+Skill+Luck+4
            this.ItemHelper.CreateWeapon(34, ItemGroups.Spears, 0, 3, 1, true, true, null), // Light Spear +3+Skill+Luck+4
            this.ItemHelper.CreateWeapon(36, ItemGroups.Swords, 10, 3, 1, true, true, null), // Light Saber +3+Skill+Luck+4
            this.ItemHelper.CreateWeapon(38, ItemGroups.Scepters, 3, 3, 1, true, true, null), // Great Hammer +3+Skill+Luck+4
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    private ItemStorage CreateMarceStore(short number)
    {
        List<Item> itemList = new ()
        {
            this.ItemHelper.CreateScroll(0, 3),   // Scroll of Fire Ball
            this.ItemHelper.CreateScroll(1, 10),  // Scroll of Power Wave
            this.ItemHelper.CreateScroll(2, 1),   // Scroll of Meteorite
            this.ItemHelper.CreateScroll(3, 6),   // Scroll of Ice
            this.ItemHelper.CreateScroll(4, 20),  // Drain Life Parchment
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    private ItemStorage CreateRheaStore(short number)
    {
        List<Item> itemList = new ()
        {
            this.ItemHelper.CreateSetItem(0, 39, ItemGroups.Helm, null, 2, 1, true), // Violent Wind Helm +2+Luck+4
            this.ItemHelper.CreateSetItem(2, 39, ItemGroups.Armor, null, 2, 1, true), // Violent Wind Armor +2+Luck+4
            this.ItemHelper.CreateSetItem(4, 39, ItemGroups.Pants, null, 2, 1, true), // Violent Wind Pants +2+Luck+4
            this.ItemHelper.CreateSetItem(6, 39, ItemGroups.Gloves, null, 2, 1, true), // Violent Wind Gloves +2+Luck+4
            this.ItemHelper.CreateSetItem(16, 39, ItemGroups.Boots, null, 2, 1, true), // Violent Wind Boots +2+Luck+4

            this.ItemHelper.CreateSetItem(18, 40, ItemGroups.Helm, null, 3, 1, true), // Red Wing Helm +3+Luck+4
            this.ItemHelper.CreateSetItem(20, 40, ItemGroups.Armor, null, 3, 1, true), // Red Wing Armor +3+Luck+4
            this.ItemHelper.CreateSetItem(22, 40, ItemGroups.Pants, null, 3, 1, true), // Red Wing Pants +3+Luck+4
            this.ItemHelper.CreateSetItem(32, 40, ItemGroups.Gloves, null, 3, 1, true), // Red Wing Gloves +3+Luck+4
            this.ItemHelper.CreateSetItem(34, 40, ItemGroups.Boots, null, 3, 1, true), // Red Wing Pants +3+Luck+4

            this.ItemHelper.CreateWeapon(36, ItemGroups.Axes, 0, 1, 1, true, false, null), // Small Axe +1+Luck+4
            this.ItemHelper.CreateWeapon(37, ItemGroups.Swords, 1, 0, 1, true, false, null), // Short Sword +0+Luck+4
            this.ItemHelper.CreateWeapon(38, ItemGroups.Axes, 1, 1, 1, true, false, null), // Hand Axe +1+Luck+4
            this.ItemHelper.CreateWeapon(39, ItemGroups.Swords, 2, 2, 1, true, false, null), // Rapier +2+Luck+4

            this.ItemHelper.CreateWeapon(48, ItemGroups.Axes, 4, 1, 1, true, false, null), // Elven Axe +1+Luck+4
            this.ItemHelper.CreateWeapon(49, ItemGroups.Swords, 0, 1, 1, true, false, null), // Kris +1+Luck+4
            this.ItemHelper.CreateWeapon(50, ItemGroups.Staff, 0, 1, 1, true, false, null), // Skull Staff +1+Luck+4
            this.ItemHelper.CreateWeapon(51, ItemGroups.Staff, 14, 1, 1, true, false, null), // Mystery Stick +1+Luck+4

            this.ItemHelper.CreateWeapon(60, ItemGroups.Staff, 15, 2, 1, true, false, null), // Violent Wind Stick +2+Luck+4
            this.ItemHelper.CreateWeapon(61, ItemGroups.Staff, 16, 3, 1, true, false, null), // Red Wing Stick +3+Luck+4
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    private ItemStorage CreateBoloStore(short number)
    {
        List<Item> itemList = new ()
        {
            this.ItemHelper.CreateWeapon(0, ItemGroups.Swords, 16, 3, 3, true, false, null), // Sword of Destruction +3+Luck+12
            this.ItemHelper.CreateWeapon(1, ItemGroups.Scepters, 3, 3, 3, true, true, null), // Great Hammer +3+Skill+Luck+12
            this.ItemHelper.CreateWeapon(2, ItemGroups.Scepters, 5, 3, 3, true, true, null), // Crystal Mace +3+Skill+Luck+12
            this.ItemHelper.CreateWeapon(3, ItemGroups.Bows, 14, 3, 3, true, true, null), // Aquagold Crossbow +3+Skill+Luck+12
            this.ItemHelper.CreateWeapon(5, ItemGroups.Bows, 16, 3, 3, true, true, null), // Saint's Crossbow +3+Skill+Luck+12
            this.ItemHelper.CreateWeapon(7, ItemGroups.Staff, 6, 3, 3, true, false, null), // Staff of Resurrection +3+Luck+12
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <summary>
    /// Creates the Premium Shop store with full equipment progression (+0 to +3) and consumables.
    /// </summary>
    private ItemStorage CreatePremiumShopStore(short number)
    {
        List<Item> itemList = new ()
        {
            // Consumables (100 each)
            this.ItemHelper.CreatePotion(0, 1, 100, 0), // Small Healing Potion x100
            this.ItemHelper.CreatePotion(1, 2, 100, 0), // Medium Healing Potion x100
            this.ItemHelper.CreatePotion(2, 3, 100, 0), // Large Healing Potion x100
            this.ItemHelper.CreatePotion(3, 4, 100, 0), // Small Mana Potion x100
            this.ItemHelper.CreatePotion(4, 5, 100, 0), // Medium Mana Potion x100
            this.ItemHelper.CreatePotion(5, 6, 100, 0), // Large Mana Potion x100
            this.ItemHelper.CreatePotion(6, 7, 100, 0), // Antidote x100
            this.ItemHelper.CreateItem(7, 10, 14, 1, 0), // Town Portal Scroll
            this.ItemHelper.CreateItem(8, 16, 13, 1, 1), // Scroll of Archangel +1
            this.ItemHelper.CreateItem(9, 17, 13, 1, 1), // Blood Bone +1
            this.ItemHelper.CreateItem(10, 17, 14, 1, 1), // Devils Eye +1
            this.ItemHelper.CreateItem(11, 18, 14, 1, 1), // Devils Key +1

            // Class Evolution Scrolls
            this.ItemHelper.CreateScroll(12, 28), // Scroll of Wizardry Enhance
            this.ItemHelper.CreateScroll(13, 29), // Scroll of Gigantic Storm
            this.ItemHelper.CreateScroll(14, 19), // Chain Lightning Parchment

            // Progression Equipment: Dark Wizard/Dark Lord (+0 to +3)
            this.ItemHelper.CreateSetItem(15, 1, ItemGroups.Helm, null, 0, 1, true), // Dragon Helm +0
            this.ItemHelper.CreateSetItem(16, 1, ItemGroups.Helm, null, 1, 1, true), // Dragon Helm +1
            this.ItemHelper.CreateSetItem(17, 1, ItemGroups.Helm, null, 2, 1, true), // Dragon Helm +2
            this.ItemHelper.CreateSetItem(18, 1, ItemGroups.Helm, null, 3, 1, true), // Dragon Helm +3
            this.ItemHelper.CreateSetItem(19, 1, ItemGroups.Armor, null, 0, 1, true), // Dragon Armor +0
            this.ItemHelper.CreateSetItem(20, 1, ItemGroups.Armor, null, 1, 1, true), // Dragon Armor +1
            this.ItemHelper.CreateSetItem(21, 1, ItemGroups.Armor, null, 2, 1, true), // Dragon Armor +2
            this.ItemHelper.CreateSetItem(22, 1, ItemGroups.Armor, null, 3, 1, true), // Dragon Armor +3
            this.ItemHelper.CreateWeapon(23, ItemGroups.Staff, 6, 0, 1, true, true, null), // Staff of Resurrection +0
            this.ItemHelper.CreateWeapon(24, ItemGroups.Staff, 6, 1, 1, true, true, null), // Staff of Resurrection +1
            this.ItemHelper.CreateWeapon(25, ItemGroups.Staff, 6, 2, 1, true, true, null), // Staff of Resurrection +2
            this.ItemHelper.CreateWeapon(26, ItemGroups.Staff, 6, 3, 1, true, true, null), // Staff of Resurrection +3

            // Progression Equipment: Dark Knight (+0 to +3)
            this.ItemHelper.CreateSetItem(27, 1, ItemGroups.Helm, null, 0, 1, true), // Dragon Helm +0 (Dark Knight)
            this.ItemHelper.CreateSetItem(28, 1, ItemGroups.Helm, null, 3, 1, true), // Dragon Helm +3 (Dark Knight)
            this.ItemHelper.CreateSetItem(29, 1, ItemGroups.Armor, null, 0, 1, true), // Dragon Armor +0 (Dark Knight)
            this.ItemHelper.CreateSetItem(30, 1, ItemGroups.Armor, null, 3, 1, true), // Dragon Armor +3 (Dark Knight)
            this.ItemHelper.CreateWeapon(31, ItemGroups.Axes, 7, 0, 1, true, true, null), // Double Blade +0
            this.ItemHelper.CreateWeapon(32, ItemGroups.Axes, 7, 1, 1, true, true, null), // Double Blade +1
            this.ItemHelper.CreateWeapon(33, ItemGroups.Axes, 7, 2, 1, true, true, null), // Double Blade +2
            this.ItemHelper.CreateWeapon(34, ItemGroups.Axes, 7, 3, 1, true, true, null), // Double Blade +3

            // Progression Equipment: Elf (+0 to +3)
            this.ItemHelper.CreateSetItem(35, 12, ItemGroups.Helm, null, 0, 1, true), // Wind Helm +0
            this.ItemHelper.CreateSetItem(36, 12, ItemGroups.Helm, null, 1, 1, true), // Wind Helm +1
            this.ItemHelper.CreateSetItem(37, 12, ItemGroups.Helm, null, 2, 1, true), // Wind Helm +2
            this.ItemHelper.CreateSetItem(38, 12, ItemGroups.Helm, null, 3, 1, true), // Wind Helm +3
            this.ItemHelper.CreateSetItem(39, 12, ItemGroups.Armor, null, 0, 1, true), // Wind Armor +0
            this.ItemHelper.CreateSetItem(40, 12, ItemGroups.Armor, null, 3, 1, true), // Wind Armor +3
            this.ItemHelper.CreateWeapon(41, ItemGroups.Bows, 13, 0, 1, true, true, null), // Bluewing Crossbow +0
            this.ItemHelper.CreateWeapon(42, ItemGroups.Bows, 13, 1, 1, true, true, null), // Bluewing Crossbow +1
            this.ItemHelper.CreateWeapon(43, ItemGroups.Bows, 13, 2, 1, true, true, null), // Bluewing Crossbow +2
            this.ItemHelper.CreateWeapon(44, ItemGroups.Bows, 13, 3, 1, true, true, null), // Bluewing Crossbow +3

            // 3rd Class Wings (High Tier)
            this.ItemHelper.CreateItem(45, 36, 12, 1, 15), // Wing of Storm +15
            this.ItemHelper.CreateItem(46, 37, 12, 1, 15), // Wing of Eternal +15
            this.ItemHelper.CreateItem(47, 38, 12, 1, 15), // Wing of Illusion +15
            this.ItemHelper.CreateItem(48, 39, 12, 1, 15), // Wing of Ruin +15
            this.ItemHelper.CreateItem(49, 40, 12, 1, 15), // Cape of Emperor +15
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <summary>
    /// Creates the Premium Free Shop store with mid-game equipment and progression (+0 to +9 excelent).
    /// </summary>
    /// <summary>
    /// Creates the premium free shop store (Premium Free Merchant - NPC 252).
    /// Mid-game progression equipment for free players with +9 upgrades.
    /// </summary>
    private ItemStorage CreatePremiumFreeShopStore(short number)
    {
        List<Item> itemList = new()
        {
            // Consumables (100 each)
            this.ItemHelper.CreatePotion(0, 1, 100, 0), // Small Healing Potion x100
            this.ItemHelper.CreatePotion(1, 2, 100, 0), // Medium Healing Potion x100
            this.ItemHelper.CreatePotion(2, 3, 100, 0), // Large Healing Potion x100
            this.ItemHelper.CreatePotion(3, 4, 100, 0), // Small Mana Potion x100
            this.ItemHelper.CreatePotion(4, 5, 100, 0), // Medium Mana Potion x100
            this.ItemHelper.CreatePotion(5, 6, 100, 0), // Large Mana Potion x100
            this.ItemHelper.CreatePotion(6, 7, 100, 0), // Antidote x100
            this.ItemHelper.CreateItem(7, 10, 14, 1, 0), // Town Portal Scroll

            // Armor Sets: +9 Luck Option
            // Dark Wizard - Legendary Set +9
            this.ItemHelper.CreateSetItem(8, 3, ItemGroups.Helm, null, 9, 0, true),    // Legendary Helm +9+Luck
            this.ItemHelper.CreateSetItem(9, 3, ItemGroups.Armor, null, 9, 0, true),   // Legendary Armor +9+Luck
            this.ItemHelper.CreateSetItem(10, 3, ItemGroups.Pants, null, 9, 0, true),  // Legendary Pants +9+Luck
            this.ItemHelper.CreateSetItem(11, 3, ItemGroups.Gloves, null, 9, 0, true), // Legendary Gloves +9+Luck
            this.ItemHelper.CreateSetItem(12, 3, ItemGroups.Boots, null, 9, 0, true),  // Legendary Boots +9+Luck

            // Dark Knight - Dragon Set +9
            this.ItemHelper.CreateSetItem(13, 1, ItemGroups.Helm, null, 9, 0, true),   // Dragon Helm +9+Luck
            this.ItemHelper.CreateSetItem(14, 1, ItemGroups.Armor, null, 9, 0, true),  // Dragon Armor +9+Luck
            this.ItemHelper.CreateSetItem(15, 1, ItemGroups.Pants, null, 9, 0, true),  // Dragon Pants +9+Luck
            this.ItemHelper.CreateSetItem(16, 1, ItemGroups.Gloves, null, 9, 0, true), // Dragon Gloves +9+Luck
            this.ItemHelper.CreateSetItem(17, 1, ItemGroups.Boots, null, 9, 0, true),  // Dragon Boots +9+Luck

            // Fairy Elf - Divine Set +9
            this.ItemHelper.CreateSetItem(18, 19, ItemGroups.Helm, null, 9, 0, true),   // Divine Helm +9+Luck
            this.ItemHelper.CreateSetItem(19, 19, ItemGroups.Armor, null, 9, 0, true),  // Divine Armor +9+Luck
            this.ItemHelper.CreateSetItem(20, 19, ItemGroups.Pants, null, 9, 0, true),  // Divine Pants +9+Luck
            this.ItemHelper.CreateSetItem(21, 19, ItemGroups.Gloves, null, 9, 0, true), // Divine Gloves +9+Luck
            this.ItemHelper.CreateSetItem(22, 19, ItemGroups.Boots, null, 9, 0, true),  // Divine Boots +9+Luck

            // Weapons: +9 Luck Skill
            this.ItemHelper.CreateWeapon(23, ItemGroups.Staff, 5, 9, 0, true, true, null),      // Legendary Staff +9+Luck+Skill
            this.ItemHelper.CreateWeapon(24, ItemGroups.Staff, 8, 9, 0, true, true, null),      // Staff of Destruction +9+Luck+Skill
            this.ItemHelper.CreateWeapon(25, ItemGroups.Swords, 9, 9, 0, true, true, null),    // Sword of Salamander +9+Luck+Skill
            this.ItemHelper.CreateWeapon(26, ItemGroups.Swords, 17, 9, 0, true, true, null),   // Dark Breaker +9+Luck+Skill
            this.ItemHelper.CreateWeapon(27, ItemGroups.Bows, 19, 9, 0, true, true, null), // Great Reign Crossbow +9+Luck+Skill
            this.ItemHelper.CreateWeapon(28, ItemGroups.Swords, 22, 9, 0, true, true, null),   // Bone Blade +9+Luck+Skill

            // Accessories
            this.ItemHelper.CreateEquippableItem(29, ItemGroups.Misc1, 8, 0, 0, false, null),    // Ring of Ice +0
            this.ItemHelper.CreateEquippableItem(30, ItemGroups.Misc1, 12, 0, 0, false, null), // Pendant of Lightning +0
            this.ItemHelper.CreateEquippableItem(31, ItemGroups.Misc1, 9, 0, 0, false, null),    // Ring of Poison +0
            this.ItemHelper.CreateEquippableItem(32, ItemGroups.Misc1, 28, 0, 0, false, null), // Pendant of Ability +0

            // Event Items - Essential for progression
            this.ItemHelper.CreateItem(33, 16, 13, 1, 1), // Scroll of Archangel +1
            this.ItemHelper.CreateItem(34, 16, 13, 1, 2), // Scroll of Archangel +2
            this.ItemHelper.CreateItem(35, 16, 13, 1, 3), // Scroll of Archangel +3
            this.ItemHelper.CreateItem(36, 17, 13, 1, 1), // Blood Bone +1
            this.ItemHelper.CreateItem(37, 17, 13, 1, 2), // Blood Bone +2
            this.ItemHelper.CreateItem(38, 17, 13, 1, 3), // Blood Bone +3
            this.ItemHelper.CreateItem(39, 17, 14, 1, 1), // Devils Eye +1
            this.ItemHelper.CreateItem(40, 17, 14, 1, 2), // Devils Eye +2
            this.ItemHelper.CreateItem(41, 17, 14, 1, 3), // Devils Eye +3
            this.ItemHelper.CreateItem(42, 18, 14, 1, 1), // Devils Key +1
            this.ItemHelper.CreateItem(43, 18, 14, 1, 2), // Devils Key +2
            this.ItemHelper.CreateItem(44, 18, 14, 1, 3), // Devils Key +3
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <summary>
    /// Creates the merchant store for 'Wandering Merchant Zyro' with premium/rare items.
    /// </summary>
    private ItemStorage CreateWanderingMerchantZyroStore(short number)
    {
        List<Item> itemList = new ()
        {
            // Jewels (crafting materials)
            this.ItemHelper.CreateItem(0, 31, 14, 1, 0), // Jewel of Guardian
            this.ItemHelper.CreateItem(1, 41, 14, 1, 0), // Gemstone
            this.ItemHelper.CreateItem(2, 42, 14, 1, 0), // Jewel of Harmony
            this.ItemHelper.CreateItem(3, 43, 14, 1, 0), // Lower Refine Stone
            this.ItemHelper.CreateItem(4, 44, 14, 1, 0), // Higher Refine Stone
            this.ItemHelper.CreateItem(5, 46, 14, 1, 0), // Jack O'Lantern Blessings
            this.ItemHelper.CreateItem(6, 47, 14, 1, 0), // Jack O'Lantern Wrath

            // Advanced scrolls for class upgrades
            this.ItemHelper.CreateScroll(7, 28), // Scroll of Wizardry Enhance
            this.ItemHelper.CreateScroll(8, 29), // Scroll of Gigantic Storm
            this.ItemHelper.CreateScroll(9, 19), // Chain Lightning Parchment
            this.ItemHelper.CreateScroll(10, 3), // Scroll of Fire Ball
            this.ItemHelper.CreateScroll(11, 10), // Scroll of Power Wave
            this.ItemHelper.CreateScroll(12, 2), // Scroll of Lightning
            this.ItemHelper.CreateScroll(13, 1), // Scroll of Meteorite

            // Event items (Archangel series)
            this.ItemHelper.CreateItem(14, 16, 13, 1, 1), // Scroll of Archangel +1
            this.ItemHelper.CreateItem(15, 16, 13, 1, 2), // Scroll of Archangel +2
            this.ItemHelper.CreateItem(16, 16, 13, 1, 3), // Scroll of Archangel +3

            // Blood Bone series
            this.ItemHelper.CreateItem(17, 17, 13, 1, 1), // Blood Bone +1
            this.ItemHelper.CreateItem(18, 17, 13, 1, 2), // Blood Bone +2
            this.ItemHelper.CreateItem(19, 17, 13, 1, 3), // Blood Bone +3

            // Devils Eye series
            this.ItemHelper.CreateItem(20, 17, 14, 1, 1), // Devils Eye +1
            this.ItemHelper.CreateItem(21, 17, 14, 1, 2), // Devils Eye +2
            this.ItemHelper.CreateItem(22, 17, 14, 1, 3), // Devils Eye +3

            // Devils Key series
            this.ItemHelper.CreateItem(23, 18, 14, 1, 1), // Devils Key +1
            this.ItemHelper.CreateItem(24, 18, 14, 1, 2), // Devils Key +2
            this.ItemHelper.CreateItem(25, 18, 14, 1, 3), // Devils Key +3

            // Premium consumables
            this.ItemHelper.CreatePotion(26, 1, 100, 0), // Small Healing Potion x100
            this.ItemHelper.CreatePotion(27, 2, 100, 0), // Medium Healing Potion x100
            this.ItemHelper.CreatePotion(28, 3, 100, 0), // Large Healing Potion x100
            this.ItemHelper.CreatePotion(29, 4, 100, 0), // Small Mana Potion x100
            this.ItemHelper.CreatePotion(30, 5, 100, 0), // Medium Mana Potion x100
            this.ItemHelper.CreatePotion(31, 6, 100, 0), // Large Mana Potion x100

            // Town Portal Scrolls
            this.ItemHelper.CreateItem(32, 10, 14, 1, 0), // Town Portal Scroll
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <summary>
    /// Creates the economy shop store (Progression Merchant - NPC 373).
    /// Mid-tier equipment for bridge between beginner and premium shops.
    /// </summary>
    /// <param name="number">The NPC number.</param>
    /// <returns>The created <see cref="ItemStorage"/>.</returns>
    protected ItemStorage CreateEconomyStore(short number)
    {
        List<Item> itemList = new()
        {
            // Mid-Tier Armor Sets (+7 with Luck)
            // Dark Wizard - Legendary Set
            this.ItemHelper.CreateSetItem(0, 3, ItemGroups.Helm, null, 7, 0, true),    // Legendary Helm +7+Luck
            this.ItemHelper.CreateSetItem(1, 3, ItemGroups.Armor, null, 7, 0, true),   // Legendary Armor +7+Luck
            this.ItemHelper.CreateSetItem(2, 3, ItemGroups.Pants, null, 7, 0, true),   // Legendary Pants +7+Luck
            this.ItemHelper.CreateSetItem(3, 3, ItemGroups.Gloves, null, 7, 0, true),  // Legendary Gloves +7+Luck
            this.ItemHelper.CreateSetItem(4, 3, ItemGroups.Boots, null, 7, 0, true),   // Legendary Boots +7+Luck

            // Dark Knight - Dragon Set
            this.ItemHelper.CreateSetItem(5, 1, ItemGroups.Helm, null, 7, 0, true),    // Dragon Helm +7+Luck
            this.ItemHelper.CreateSetItem(6, 1, ItemGroups.Armor, null, 7, 0, true),   // Dragon Armor +7+Luck
            this.ItemHelper.CreateSetItem(7, 1, ItemGroups.Pants, null, 7, 0, true),   // Dragon Pants +7+Luck
            this.ItemHelper.CreateSetItem(8, 1, ItemGroups.Gloves, null, 7, 0, true),  // Dragon Gloves +7+Luck
            this.ItemHelper.CreateSetItem(9, 1, ItemGroups.Boots, null, 7, 0, true),   // Dragon Boots +7+Luck

            // Mid-Tier Weapons (+7)
            this.ItemHelper.CreateWeapon(10, ItemGroups.Staff, 5, 7, 0, true, false, null),      // Legendary Staff +7+Luck
            this.ItemHelper.CreateWeapon(11, ItemGroups.Swords, 9, 7, 0, true, false, null),    // Sword of Salamander +7+Luck
            this.ItemHelper.CreateWeapon(12, ItemGroups.Bows, 19, 7, 0, true, false, null), // Great Reign Crossbow +7+Luck

            // Jewels (Economy supply)
            this.ItemHelper.CreateItem(13, 13, 14, 1, 0), // Jewel of Bless
            this.ItemHelper.CreateItem(14, 14, 14, 1, 0), // Jewel of Soul
            this.ItemHelper.CreateItem(15, 15, 12, 1, 0), // Jewel of Chaos
            this.ItemHelper.CreateItem(16, 16, 14, 1, 0), // Jewel of Life

            // Utility Items
            this.ItemHelper.CreateItem(17, 10, 14, 1, 0), // Town Portal Scroll
            this.ItemHelper.CreateItem(18, 3, 13, 1, 0),  // Horn of Dinorant
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <summary>
    /// Creates the wings shop store (Wings Merchant - NPC 374).
    /// Dedicated wings store with Level 1 free wings and Level 2 premium wings.
    /// </summary>
    /// <param name="number">The NPC number.</param>
    /// <returns>The created <see cref="ItemStorage"/>.</returns>
    protected ItemStorage CreateWingsStore(short number)
    {
        List<Item> itemList = new()
        {
            // Level 1 Wings (Free Shop)
            this.ItemHelper.CreateEquippableItem(0, ItemGroups.Orbs, 0, 0, 0, false, null),   // Wings of Elf +0
            this.ItemHelper.CreateEquippableItem(1, ItemGroups.Orbs, 1, 0, 0, false, null),   // Wings of Heaven +0
            this.ItemHelper.CreateEquippableItem(2, ItemGroups.Orbs, 2, 0, 0, false, null),   // Wings of Satan +0
            this.ItemHelper.CreateEquippableItem(3, ItemGroups.Orbs, 41, 0, 0, false, null),  // Wings of Curse +0
            this.ItemHelper.CreateEquippableItem(4, ItemGroups.Orbs, 49, 0, 0, false, null),  // Cape of Fighter +0

            // Level 2 Wings (Premium)
            this.ItemHelper.CreateEquippableItem(5, ItemGroups.Orbs, 3, 0, 0, false, null),   // Wings of Spirits +0
            this.ItemHelper.CreateEquippableItem(6, ItemGroups.Orbs, 4, 0, 0, false, null),   // Wings of Soul +0
            this.ItemHelper.CreateEquippableItem(7, ItemGroups.Orbs, 5, 0, 0, false, null),   // Wings of Dragon +0
            this.ItemHelper.CreateEquippableItem(8, ItemGroups.Orbs, 6, 0, 0, false, null),   // Wings of Darkness +0
            this.ItemHelper.CreateEquippableItem(9, ItemGroups.Orbs, 42, 0, 0, false, null),  // Wings of Despair +0
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }

    /// <summary>
    /// Creates the premium cash shop store (Premium Cash Merchant - NPC 258).
    /// End-game equipment with +11~+13 upgrade levels.
    /// </summary>
    /// <param name="number">The NPC number.</param>
    /// <returns>The created <see cref="ItemStorage"/>.</returns>
    protected ItemStorage CreatePremiumCashStore(short number)
    {
        List<Item> itemList = new()
        {
            // Premium End-Game Armor Sets (+11~+13)
            // Dark Wizard - Grand Soul Set +12
            this.ItemHelper.CreateSetItem(0, 18, ItemGroups.Helm, null, 12, 0, true),   // Grand Soul Helm +12
            this.ItemHelper.CreateSetItem(1, 18, ItemGroups.Armor, null, 12, 0, true),  // Grand Soul Armor +12
            this.ItemHelper.CreateSetItem(2, 18, ItemGroups.Pants, null, 12, 0, true),  // Grand Soul Pants +12
            this.ItemHelper.CreateSetItem(3, 18, ItemGroups.Gloves, null, 12, 0, true), // Grand Soul Gloves +12
            this.ItemHelper.CreateSetItem(4, 18, ItemGroups.Boots, null, 12, 0, true),  // Grand Soul Boots +12

            // Dark Knight - Dragon Knight Set +13
            this.ItemHelper.CreateSetItem(5, 29, ItemGroups.Helm, null, 13, 0, true),   // Dragon Knight Helm +13
            this.ItemHelper.CreateSetItem(6, 29, ItemGroups.Armor, null, 13, 0, true),  // Dragon Knight Armor +13
            this.ItemHelper.CreateSetItem(7, 29, ItemGroups.Pants, null, 13, 0, true),  // Dragon Knight Pants +13
            this.ItemHelper.CreateSetItem(8, 29, ItemGroups.Gloves, null, 13, 0, true), // Dragon Knight Gloves +13
            this.ItemHelper.CreateSetItem(9, 29, ItemGroups.Boots, null, 13, 0, true),  // Dragon Knight Boots +13

            // Fairy Elf - Divine Set +11
            this.ItemHelper.CreateSetItem(10, 19, ItemGroups.Helm, null, 11, 0, true),   // Divine Helm +11
            this.ItemHelper.CreateSetItem(11, 19, ItemGroups.Armor, null, 11, 0, true),  // Divine Armor +11
            this.ItemHelper.CreateSetItem(12, 19, ItemGroups.Pants, null, 11, 0, true),  // Divine Pants +11
            this.ItemHelper.CreateSetItem(13, 19, ItemGroups.Gloves, null, 11, 0, true), // Divine Gloves +11
            this.ItemHelper.CreateSetItem(14, 19, ItemGroups.Boots, null, 11, 0, true),  // Divine Boots +11

            // Premium End-Game Weapons (+11~+13)
            this.ItemHelper.CreateWeapon(15, ItemGroups.Staff, 11, 12, 0, true, false, null),      // Staff of Kundun +12+Luck
            this.ItemHelper.CreateWeapon(16, ItemGroups.Swords, 17, 13, 0, true, false, null),    // Dark Breaker +13+Luck
            this.ItemHelper.CreateWeapon(17, ItemGroups.Bows, 16, 11, 0, true, false, null), // Saint Crossbow +11+Luck

            // Level 2 Wings (Premium)
            this.ItemHelper.CreateEquippableItem(18, ItemGroups.Orbs, 5, 0, 0, false, null),  // Wings of Dragon
            this.ItemHelper.CreateEquippableItem(19, ItemGroups.Orbs, 4, 0, 0, false, null),  // Wings of Soul
            this.ItemHelper.CreateEquippableItem(20, ItemGroups.Orbs, 42, 0, 0, false, null), // Wings of Despair
            this.ItemHelper.CreateEquippableItem(21, ItemGroups.Orbs, 3, 0, 0, false, null),  // Wings of Spirits
            this.ItemHelper.CreateEquippableItem(22, ItemGroups.Orbs, 6, 0, 0, false, null),  // Wings of Darkness
        };

        var storage = this.CreateMerchantStore(itemList);
        storage.SetGuid(number);
        return storage;
    }
}