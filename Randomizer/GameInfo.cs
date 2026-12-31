using System.Collections.Generic;
using Momo4Injection.Data.Randomizer;

namespace Momo4Randomizer
{
    
// All of the shops in the game, using internal numbering
public enum Shops : int
{
    KarstCity = 0,
    ForlornMonsatery = 1,
    SubterraneanGrave = 2,
    WhiteleafMemorialPark = 3,
    CinderChambers_1 = 4,
    CinderChambers_2 = 5,
    RoyalPinacotheca = 6,
}

public static class GameInfo
{
    //Mapping of item source to what pointer points to the string that gets displayed when you pick it up.
    //-1 means that it does not have a string attached (shop source)
    public static readonly int[] sourceToStringMapping = {1, 2, 1, 6, 10, 18, 8, 5, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, 20, 22, 1, 24, 11, 12, 1, 9, 21, 30, 31, 3, 4, 14, 19, 13, 5, 25, 23, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 27, 26, 28, 29, 15, 16, 17};
    public static readonly int RANDOMIZER_SOURCE_AMOUNT = sourceToStringMapping.Length;
    public const int GET_ITEM_STRING_AMNT = 32;

    public const int BOSS_LOCATION_START = 31;

    // List of items which have charges
    public readonly static List<int> chargeItems = new List<int>() {
        (int)Items.Bellflower, (int)Items.Passiflora, (int)Items.TaintedMissive, (int)Items.IvoryBug
    };

    // The level ID of the final boss
    public const int FINAL_BOSS_LEVEL_ID = 232;

    // A Mapping from level id to the name of the boss which is found there
    public static readonly Dictionary<int, string> bossNameDictionary = new  Dictionary<int, string>() {
        {53, "Antrhopod Demon Edea"},
        {73, "Lubella, the Witch of Decay"},
        {141, "Derelict Frida"},
        {193, "The Heretical Arsonist"},
        {153, "Lubella, the Witch of Decay"},
        {104, "Pardoner Fennel"},
        {97, "Archpriestess Choir"},
        {212, "Duchess Lupiar & Royal Huntress Magnolia"},
        {FINAL_BOSS_LEVEL_ID, "The Accurst Queen of Karst"},
    };

    // List of unused items to give as shop placeholder items 
    public static readonly List<int> shopPlaceholderItems = new List<int>() {
        (int)Items.ShopPlaceholder1, (int)Items.ShopPlaceholder2, (int)Items.ShopPlaceholder3, (int)Items.ShopPlaceholder4
    };

    // How Much the health amount should change per the game's difficulty
    public static double GetHealthChangePerDifficulty(double version, int difficulty)
    {
        if (version == 1.05)
        {
            return new double[] {0, 2, 1, 1}[difficulty - 1];
        }
        else
        {
            return new double[] {2, 2, 1, 1}[difficulty - 1];
        }
    }

    // List of items which are keys that open doors
    public static readonly List<int> doorKeys = new List<int> {
        (int) Items.GardenKey, (int)Items.CinderKey, (int)Items.MonasteryKey
    };
    
    // List of rooms which with locked doors that correspond to the keys
    public static readonly List<List<int>> lockedDoorLocations = new List<List<int>> () {
        new List<int> {145, 84},
        new List<int> {183},
        new List<int> {99}
    };

    // Level ID's which contain shops(Same ordering used everywhere)
    // Karst City, Forlorn Monsatery, Subterranean Grave, Whiteleaf Memorial Park, Cinder Chambers 1, Cinder Chambers 2, Royal Pinacotheca
    public static readonly List<int> shopLocations = new List<int> {
        63, 111, 127, 160, 181, 187, 205
    };

    // List of the items originally in each of the shops 
    public static readonly List<List<int>> originalShopItems = new List<List<int>> {
        new List<int> {8, 9, 10},
        new List<int> {9},
        new List<int> {11, 12},
        new List<int> {13},
        new List<int> {14, 10},
        new List<int> {15, 10, 16},
        new List<int> {17, 18, 19}
    };

    // Get the shop offsets
    public static List<List<int>> GetShopOffsets(double version)
    {
        if (version == 1.05)
            return new List<List<int>>
            {
                new List<int> { 207, 203, 213 },
                new List<int> { 203 },
                new List<int> { 221, 199 },
                new List<int> { 5 },
                new List<int> { 8, 213 },
                new List<int> { 235, 213, 205 },
                new List<int> { 224, 234, 11 }
            };

        else 
            return new List<List<int>>
            {
                new List<int> { 208, 204, 214 },
                new List<int> { 204 },
                new List<int> { 222, 200 },
                new List<int> { 5 },
                new List<int> { 8, 214 },
                new List<int> { 236, 214, 206 },
                new List<int> { 225, 235, 11 }
            };
    }

    public const int SHOP_SIZE = 12;

    // Names and Descriptions of the placeholder shop items
    public static readonly List<string> placeholderShopNames = new List<string> {
        "Placeholder", "Placeholder", "Placeholder", "Sold Out",
    };

    public static readonly List<string> placeholderShopDescription = new List<string> {
        "Placeholder #1", "Placeholder #2", "Placeholder #3", "Sorry!",
    };

    // Mapping of custom item ids to their shop descriptions
    public static readonly Dictionary<int, string> customItemShopDescriptions = new Dictionary<int, string> {
        { (int) Items.IvorySwarm, "5 Ivory Bugs" },
        { (int) Items.VitalityFragment, "+ Max HP" }, // Does not have a description in the game, so we need to make one.
        { (int) Items.VitalityChunk, "++ Max HP" },
    };

    // Ordered amount of munny to drop for each munny item.
    public static readonly List<int> MunnyAmounts = 
        new List<int> { 1, 10, 50, 100, 250, 500, 999 };
}
}