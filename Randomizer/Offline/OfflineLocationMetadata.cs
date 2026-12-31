using System.Collections.Generic;
using System.Linq;
using Momo4Injection.Data.Randomizer;

namespace Momo4Randomizer.Offline
{
    /// <summary>
    /// Offline progression requirements keyed by the location IDs in GameInfo.sourceIdMapping.
    /// </summary>
    internal static class OfflineLocationMetadata
    {
        internal const int PocketIncensoryShopLocation = 19; // Sold out. The boss drop is location 34.

        private static readonly HashSet<int> BossLocations = new HashSet<int> { 31, 32, 33, 34, 35, 36, 37, 38 };

        private static readonly Items[] AllCrestFragments =
        {
            Items.FragmentBowPow, Items.FragmentBowQuick, Items.FragmentDash, Items.FragmentWarp
        };

        private static readonly Items[] AllCrestFragmentsAndCatSphere =
            AllCrestFragments.Concat(new[] { Items.CatSphere }).ToArray();

        private static readonly Items[] GardenAccess = { Items.GardenKey, Items.BackmanPatch };
        private static readonly Items[] CatAccess = { Items.CatSphere, Items.FragmentDash };

        private static readonly Dictionary<int, Items[]> HardRequirements = new Dictionary<int, Items[]>
        {
            [7] = new[] { Items.MonasteryKey }, // Tainted Missive
            [17] = AllCrestFragments, // Violet Sprite
            [18] = AllCrestFragments, // Quick Arrows
            [20] = AllCrestFragments, // Black Sachet
            [21] = AllCrestFragments, // Sealed Wind
            [22] = AllCrestFragments, // Bellflower
            [24] = new[] { Items.CatSphere }, // Dirty Shroom
            [27] = new[] { Items.MonasteryKey, Items.CatSphere }, // Soft Tissue
            [28] = new[] { Items.CatSphere, Items.SealedWind }, // Fresh Spring Leaf
            [29] = new[] { Items.HazelBadge }, // Blessing Charm
            [30] = new[] { Items.DirtyShroom }, // Rotten Bellflower trade
            [37] = new[] { Items.SoftTissue }, // Bloodstained Tissue
            [38] = AllCrestFragments, // Heavy Arrows
            [47] = new[] { Items.CatSphere }, // Vitality Fragment
            [48] = new[] { Items.CatSphere }, // Vitality Fragment
            [49] = new[] { Items.CinderKey }, // Vitality Fragment
            [54] = AllCrestFragments, // Vitality Fragment
            [55] = AllCrestFragmentsAndCatSphere, // Vitality Fragment
            [63] = new[] { Items.CatSphere }, // Ivory Bug
            [65] = new[] { Items.CatSphere }, // Ivory Bug
            [67] = new[] { Items.CatSphere }, // Ivory Bug
            [68] = new[] { Items.CatSphere }, // Ivory Bug
            [69] = new[] { Items.MonasteryKey }, // Ivory Bug
            [70] = new[] { Items.MonasteryKey, Items.CatSphere }, // Ivory Bug
            [72] = AllCrestFragments, // Ivory Bug
            [74] = AllCrestFragmentsAndCatSphere, // Ivory Bug
            [75] = AllCrestFragmentsAndCatSphere, // Ivory Bug
            [77] = new[] { Items.CatSphere }, // Dash Crest Fragment
            [78] = new[] { Items.MonasteryKey } // Bow Power Crest Fragment
        };

        private static readonly Dictionary<int, Items[]> SoftRequirements = new Dictionary<int, Items[]>
        {
            [13] = GardenAccess, // Dull Pearl
            [25] = GardenAccess, // Cat Sphere
            [35] = GardenAccess, // Torn Branch
            [54] = CatAccess, // Vitality Fragment
            [66] = CatAccess, // Ivory Bug
            [72] = CatAccess, // Ivory Bug
            [80] = GardenAccess, // Bellflower trade
            [81] = GardenAccess // Hazel Badge trade
        };

        private static readonly Dictionary<int, int> IvoryBugRequirements = new Dictionary<int, int>
        {
            [80] = 10, // Bellflower trade
            [81] = 15, // Hazel Badge trade
            [82] = 20  // Passiflora trade
        };

        private static readonly Dictionary<int, int> CrestFragmentRequirements = new Dictionary<int, int>
        {
            [29] = 3 // Blessing Charm trade
        };

        internal static bool IsBossLocation(int locationId) => BossLocations.Contains(locationId);

        internal static bool IsCrestFragment(Items item) => AllCrestFragments.Contains(item);

        internal static bool CanReach(int locationId, HashSet<Items> items, int ivoryBugs, int crestFragments, bool hardMode)
        {
            if (IvoryBugRequirements.TryGetValue(locationId, out int bugsRequired) && ivoryBugs < bugsRequired)
                return false;

            if (CrestFragmentRequirements.TryGetValue(locationId, out int fragmentsRequired) && crestFragments < fragmentsRequired)
                return false;

            if (HardRequirements.TryGetValue(locationId, out Items[] required) && !required.All(items.Contains))
                return false;

            // The Backman Patch route into the garden is only in logic in Hard Mode.
            return !SoftRequirements.TryGetValue(locationId, out Items[] alternatives)
                || alternatives.Any(item => items.Contains(item) && (hardMode || item != Items.BackmanPatch));
        }
    }
}
