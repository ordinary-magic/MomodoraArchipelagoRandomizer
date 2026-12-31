using System;
using System.Collections.Generic;
using System.Linq;
using Momo4Injection.Data.Randomizer;

namespace Momo4Randomizer.Offline
{
    public class OfflineSettings: IRandomizationSettings
    {
        public bool BugsEnabled { get; }
        public bool HardMode { get; }
        public bool VitalityEnabled { get; }
        public string Seed { get; }

        // Multiplayer feature, not supported by offline rando
        public bool ShouldDeathLink(int levelId) => false;

        // Not *currently* a feature of the offline rando, but could be
        public bool ShouldFastKill(int levelId) => false;

        // Probably this is a qol feature that should be enabled.
        public bool ShouldSpiderMerchantKill() => true;

        /// <summary>
        /// Create an offline mode settings class.
        /// </summary>
        /// <param name="bugs">Are Ivory Bugs enabled.</param>
        /// <param name="vitality">Are Vitality Fragments enabled.</param>
        /// <param name="hardMode">Is Hard Mode enabled.</param>
        /// <param name="seed">A string rng seed.</param>
        public OfflineSettings(bool bugs, bool vitality, bool hardMode, string seed)
        {
            BugsEnabled = bugs;
            VitalityEnabled = vitality;
            HardMode = hardMode;
            
            if (seed == null || seed == "")
                Seed = GetRandomSeed();
            else
                Seed = seed;
        }

        /// <summary>
        /// Generate a seed using text from the game.
        /// </summary>
        /// <returns>A string seed.</returns>
        public static string GetRandomSeed()
        {
            // Collect a list of item names to use as sentence objects
            var objects = new List<string>();
            foreach (Items item in Enum.GetValues(typeof(Items)))
            {
                if (item <= Items.VitalityFragment) // is a "real" item
                {
                    string name = item.GetDisplayName();
                    if (!name.Contains("Placeholder")) // Ignore "Placheolder" items
                        objects.Add(name);
                }
            }

            // Add some "extra" words
            objects.Add("Momodora");
            objects.Add("Meow :3");
            objects.Add("Kaho");
            objects.Add("Cath");

            // Get every boss name (without spaces, and splitting up paired bosses)
            var subjects = GameInfo.bossNameDictionary.Values
                .SelectMany(name => name.Split('&'))
                .Select(name => name.Trim())
                .ToList();
            
            // Add some extras
            subjects.Add("Kaho");
            subjects.Add("Cath");
            subjects.Add("Momo");
            subjects.Add("Dora");

            // Return a random combination (eg "Accurst Queen of Karst, fan of Ivory Bugs")
            var random = new Random();
            string from(List<string> source) => source[random.Next(source.Count)];
            return from(subjects) + " and her " + from(objects) + ", " + from(objects) + ", and " + from(objects) + ".";
        }
    }
}