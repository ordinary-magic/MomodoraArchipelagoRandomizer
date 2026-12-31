using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Momo4Injection.Data.Randomizer;

namespace Momo4Randomizer.Offline
{
    /// <summary>
    /// Offline mode randomization setup class.
    /// </summary>
    public class OfflineRandomization: RandomizationProvider
    {
        private static readonly Items[] PriorityItems =
        {
            Items.FragmentBowPow, Items.FragmentBowQuick, Items.FragmentDash, Items.FragmentWarp,
            Items.FreshSpringLeaf, Items.CatSphere, Items.GardenKey, Items.MonasteryKey, Items.CinderKey,
            Items.BackmanPatch, Items.IvoryBug, Items.VitalityFragment
        };

        /// <summary>
        /// The randomizer settings
        /// </summary>
        public OfflineSettings Settings { get; }

        /// <summary>
        /// Create an instance of the offline randomization provider.
        /// </summary>
        /// <param name="settings">Randomization settings to use.</param>
        public OfflineRandomization(OfflineSettings settings, Action<string> ShowMessage, Action<string> Log) : base(ShowMessage, Log)
        {
            Settings = settings;
        }

        /// <summary>
        /// Override the abstract initialize method, but nothing need be done in it.
        /// </summary>
        /// <param name="_giveItem">(Unused) Method to give an item to the player at an arbitrary time.</param>
        /// <param name="_killPlayer">(Unused) Method to kill the player on command.</param>
        /// <returns>An awaitable task indicating this thread's completion.</returns>
        public override Task InitializeRandomizer(Action<int> _giveItem, Action<string> _killPlayer) => Task.CompletedTask;
        
        /// <summary>
        /// Fetch the item placements from the archipelago server.
        /// </summary>
        /// <returns>A dictionary mapping source location -> randomized item for all randomized items.</returns>
        public override Task<Dictionary<int, (int, string)>> RandomizeItems()
        {
            if (!TryGeneratePlacements(Hash(Settings.Seed), out Dictionary<int, int> placements))
            {
                string message = $"Could not generate an offline layout for seed {Settings.Seed}.";
                ShowMessage(message);
                return Task.FromException<Dictionary<int, (int, string)>>(new InvalidOperationException(message));
            }

            ShowMessage($"Using seed: \"{Settings.Seed}\"");
            var result = new Dictionary<int, (int, string)>();
            foreach (var placement in placements.OrderBy(placement => placement.Key))
            {
                Items item = (Items)placement.Value;
                result[placement.Key] = (placement.Value, item.GetDisplayName());
            }
            return Task.FromResult(result);
        }

        private bool TryGeneratePlacements(int seed, out Dictionary<int, int> placements)
        {
            Random random = new Random(seed);
            int[] allLocations = PickupLocations.sourceIdMapping.Keys
                .Where(location => location != OfflineLocationMetadata.PocketIncensoryShopLocation)
                .OrderBy(location => location)
                .ToArray();

            int[] shuffledLocations = allLocations
                .Where(ShouldRandomize)
                .OrderBy(location => random.Next())
                .ToArray();

            // Fixed rewards still count toward progression once their vanilla locations are reachable.
            var shuffledSet = new HashSet<int>(shuffledLocations);
            Dictionary<int, int> sourcesByReward = allLocations
                .Where(location => !shuffledSet.Contains(location))
                .ToDictionary(location => location);

            int[] rewards = PriorityItems
                .SelectMany(item => shuffledLocations.Where(location => PickupLocations.sourceIdMapping[location] == (int)item))
                .Concat(shuffledLocations.Where(location => !PriorityItems.Contains((Items)PickupLocations.sourceIdMapping[location])))
                .ToArray();

            if (!AssignSources(allLocations, shuffledLocations, rewards, 0, sourcesByReward, new HashSet<int>()))
            {
                placements = null;
                return false;
            }

            placements = shuffledLocations.ToDictionary(reward => sourcesByReward[reward], reward => PickupLocations.sourceIdMapping[reward]);
            return true;
        }

        private bool ShouldRandomize(int location)
        {
            Items item = (Items)PickupLocations.sourceIdMapping[location];
            return item != Items.DirtyShroom
                && (Settings.BugsEnabled || item != Items.IvoryBug)
                && (Settings.VitalityEnabled || item != Items.VitalityFragment)
                && (Settings.HardMode || !OfflineLocationMetadata.IsBossLocation(location));
        }

        private bool AssignSources(int[] allLocations, int[] shuffledLocations, int[] rewards, int index,
            Dictionary<int, int> sourcesByReward, HashSet<int> usedSources)
        {
            if (index == rewards.Length)
                return true;

            int reward = rewards[index];
            foreach (int source in shuffledLocations)
            {
                if (!usedSources.Add(source))
                    continue;

                sourcesByReward.Add(reward, source);
                if (ArePlacementsReachable(allLocations, shuffledLocations, sourcesByReward) &&
                    AssignSources(allLocations, shuffledLocations, rewards, index + 1, sourcesByReward, usedSources))
                    return true;

                sourcesByReward.Remove(reward);
                usedSources.Remove(source);
            }

            return false;
        }

        private bool ArePlacementsReachable(int[] allLocations, int[] shuffledLocations, Dictionary<int, int> sourcesByReward)
        {
            var reachedRewards = new HashSet<int>();
            var reachedItems = new HashSet<Items>();
            int ivoryBugs = 0;
            int crestFragments = 0;
            int previousCount;

            // Unplaced rewards are optimistically reachable. With every reward placed, this is a full check.
            do
            {
                previousCount = reachedRewards.Count;
                foreach (int reward in allLocations)
                {
                    if (reachedRewards.Contains(reward))
                        continue;

                    if (sourcesByReward.TryGetValue(reward, out int source)
                        && !OfflineLocationMetadata.CanReach(source, reachedItems, ivoryBugs, crestFragments, Settings.HardMode))
                        continue;

                    reachedRewards.Add(reward);
                    Items item = (Items)PickupLocations.sourceIdMapping[reward];
                    reachedItems.Add(item);
                    if (item == Items.IvoryBug)
                        ivoryBugs++;
                    else if (OfflineLocationMetadata.IsCrestFragment(item))
                        crestFragments++;
                }
            } while (reachedRewards.Count > previousCount);

            return shuffledLocations.All(reachedRewards.Contains);
        }

        /// <summary>
        /// Compute the integer hash of a given string seed.
        /// </summary>
        private static int Hash(string seed)
        {
             using (var md5 = MD5.Create())
               return BitConverter.ToInt32(md5.ComputeHash(Encoding.UTF8.GetBytes(seed)), 0);
        }

        /// <summary>
        /// Undo any randomization and free any resources used by the randomizer.
        /// </summary>
        /// <remarks>
        /// Things set by SetupLocation (Memory watchers and Shops) are already undone by the randomizer class,
        ///  so its very likely that this method will be empty.
        /// </remarks>
        public override void Teardown()
        {
            // Nothing to do
        }
    }
}