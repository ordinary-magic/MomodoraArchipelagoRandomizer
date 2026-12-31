using System.Text.RegularExpressions;

namespace Momo4Injection.Data.Randomizer
{
    /// <summary>
    /// All of the items in the game, using their internal numbering
    /// </summary>
    public enum Items : int
    {
        AdornedRing = 1,
        NecklaceOfSacrifice = 2,
        Bellflower = 4,
        AstralCharm = 5,
        EdeaPearl = 6,
        DullPearl = 7,
        RedRing = 8,
        MagnetStone = 9,
        RottenBellflower = 10,
        FaerieTear = 11,
        ImpurityFlask = 13,
        Passiflora = 14,
        CrystalSeed = 15,
        MedalOfEquivalence = 16,
        TaintedMissive = 17,
        BlackSachet = 18,
        ShopPlaceholder1 = 19,
        ShopPlaceholder2 = 20,
        RingOfCandor = 21,
        SmallCoin = 22,
        BackmanPatch = 23,
        CatSphere = 24,
        HazelBadge = 25,
        TornBranch = 26,
        MonasteryKey = 27,
        ShopPlaceholder3 = 29,
        ShopPlaceholder4 = 30,
        ClarityShard = 31,
        DirtyShroom = 32,
        IvoryBug = 34,
        VioletSprite = 35,
        SoftTissue = 36,
        GardenKey = 37,
        SparseThread = 38,
        BlessingCharm = 39,
        HeavyArrows = 40,
        BloodstainedTissue = 41,
        MapleLeaf = 42,
        FreshSpringLeaf = 43,
        PocketIncensory = 44,
        Birthstone = 45,
        QuickArrows = 46,
        DrillingArrows = 47,
        SealedWind = 48,
        CinderKey = 49,
        FragmentBowPow = 50,
        FragmentBowQuick = 51,
        FragmentDash = 52,
        FragmentWarp = 53,
        VitalityFragment = 54,
        
        // The following are "items" which do not exist in the base game
        Munny1 = 56,
        Munny10 = 57,
        Munny50 = 58,
        Munny100 = 59,
        Munny250 = 60,
        Munny500 = 61,
        Munny999 = 62,
        IvorySwarm = 63,
        VitalityChunk = 64,

        // Randomizer flags
        ArchipelagoItem = 254,
        None = 255 // Placeholder item type
    };
    
    public static class ItemExtensions
    {
        /// <summary>
        /// Get a "display" name for a given item, eg, capitalized and with spaces inserted.
        /// </summary>
        public static string GetDisplayName(this Items item)
            => Regex.Replace(item.ToString(), @"(?<=[a-z])(?=[A-Z])", " ");

        /// <summary>
        /// Check if this item is a "real" (base game) item.
        /// </summary>
        public static bool IsRealItem(this Items item) => item <= Items.VitalityFragment;
    }
}
