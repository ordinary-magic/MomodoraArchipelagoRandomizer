using System;
using System.Collections.Generic;
using System.Linq;
using LiveSplit.Options;
using Momo4Injection.Data.Randomizer;
using Momo4Randomizer.Archipelago;

namespace Momo4Randomizer
{

    /// <summary>
    /// Class to track run state information, split off from the randomizer.
    /// </summary>
    public class ProgressTracker
    {
        public List<bool> hasChargeItem;
        public List<bool> hasSavedChargeItem;
        public bool hasFoundGreenLeaf;
        public bool hasSavedFoundGreenLeaf;
        public bool hasBathedLeaf;
        public bool hasSavedBathedLeaf;
        public bool hasCatSphere;
        public bool hasSavedCatSphere;
        public double unlocked;
        public List<bool> hasSavedKey;
        public List<bool> hasKey;
        public bool hasWarp;
        public bool hasSavedWarp;
        public List<List<bool>> hasBoughtItem;
        public List<List<bool>> hasSavedBoughtItem;

        public ProgressTracker()
        {
            hasChargeItem = Enumerable.Repeat(false, GameInfo.chargeItems.Count).ToList();
            hasSavedChargeItem = Enumerable.Repeat(false, GameInfo.chargeItems.Count).ToList();

            hasKey = Enumerable.Repeat(false, GameInfo.doorKeys.Count).ToList();
            hasSavedKey = Enumerable.Repeat(false, GameInfo.doorKeys.Count).ToList();

            hasBathedLeaf = false;
            hasSavedBathedLeaf = false;
            hasFoundGreenLeaf = false;
            hasSavedFoundGreenLeaf = false;
            hasWarp = false;
            hasSavedWarp = false;
            hasCatSphere = false;
            hasSavedCatSphere = false;

            hasBoughtItem = new List<List<bool>>
        {
            new List<bool> { false, false, false },
            new List<bool> { false },
            new List<bool> { false, false },
            new List<bool> { false },
            new List<bool> { false, false },
            new List<bool> { false, false, false },
            new List<bool> { false, false, false } // Pocket Incensory is banned from the shop to avoid accidental duplicates
        };
            hasSavedBoughtItem = new List<List<bool>>
        {
            new List<bool> { false, false, false },
            new List<bool> { false },
            new List<bool> { false, false },
            new List<bool> { false },
            new List<bool> { false, false },
            new List<bool> { false, false, false },
            new List<bool> { false, false, false } // Pocket Incensory is banned from the shop to avoid accidental duplicates
        };
        }

        /// <summary>
        /// Load saved randomizer state information. (archipelago only)
        /// </summary>
        /// <param name="provider">The randomization provider.</param>
        /// <param name="log">Method to log status.</param>
        public void LoadRandomizerState(RandomizationProvider provider, Action<string> log)
        {
            if (provider is ArchipelagoClient archipelago)
            {
                hasChargeItem = GameInfo.chargeItems.Select(archipelago.HasItem).ToList();
                hasKey = GameInfo.doorKeys.Select(archipelago.HasItem).ToList();
                hasBathedLeaf = archipelago.HasLocation(PickupLocations.sourceIdMapping.First(pair => pair.Value == (int)Items.FreshSpringLeaf).Key);
                hasFoundGreenLeaf = archipelago.HasItem((int)Items.FreshSpringLeaf);
                hasWarp = archipelago.HasItem((int)Items.FragmentWarp);
                hasCatSphere = archipelago.HasItem((int)Items.CatSphere);
                hasBoughtItem = GetPurchaseHistory(GameInfo.originalShopItems, archipelago.HasLocation);
                SaveVariables(log);
            }
            else
                log($"Cant load save data for {provider.GetType()} randomizer source.");
        }

        /// <summary>
        /// Mark pending state updates as "saved" as the game is saved
        /// TODO: Fix the log formatting
        /// </summary>
        /// <param name="log">Method to write to the log.</param>
        public void SaveVariables(Action<string> log)
        {
            log("Saving variables");
            //log("Item Charges & keys:\n");
            for (int i = 0; i < hasChargeItem.Count; i++)
            {
                //log("SavedChargeItem[" + i + "]: " + hasSavedChargeItem[i] + " = ChargeItem[" + i + "]: " + hasChargeItem[i] + "\n");
                hasSavedChargeItem[i] = hasChargeItem[i];
            }
            for (int i = 0; i < hasSavedKey.Count; i++)
            {
                //log("SavedKey[" + i + "]: " + hasSavedKey[i] + " = Key[" + i + "]: " + hasKey[i] + "\n");
                hasSavedKey[i] = hasKey[i];
            }
            //log("\nShop items:\n");
            for (int i = 0; i < hasBoughtItem.Count; i++)
            {
                log("\n" + Enum.GetName(typeof(Shops), i) + " shop:\n");
                for (int j = 0; j < hasBoughtItem[i].Count; j++)
                {
                    //log("SavedItemBought[" + i + "][" + j + "]: " + hasSavedBoughtItem[i][j] +
                    //            " = ItemBought[" + i + "][" + j + "]: " + hasBoughtItem[i][j] + "\n");
                    hasSavedBoughtItem[i][j] = hasBoughtItem[i][j];
                }
            }
            //log("\nSavedLeafBathed: " + hasSavedBathedLeaf + " = LeafBathed: " + hasBathedLeaf + "\n");
            hasSavedBathedLeaf = hasBathedLeaf;
            //log("SavedLeafFound: " + hasSavedFoundGreenLeaf + " = LeafFound: " + hasFoundGreenLeaf + "\n");
            hasSavedFoundGreenLeaf = hasFoundGreenLeaf;
            //log("SavedhasWarp: " + hasSavedWarp + " = hasWarp: " + hasWarp + "\n");
            hasSavedWarp = hasWarp;
            //log("SavedhasCatSphere: " + hasSavedCatSphere + " = hasCatSphere: " + hasCatSphere + "\n");
            hasSavedCatSphere = hasCatSphere;
            log("Finished saving game state");
        }

        /// <summary>
        /// Load the "saved" values into the current ones, such as when we die and lose unsaved progress
        /// TODO: Fix the log formatting
        /// </summary>
        /// <param name="log">Log to write to.</param>
        public void LoadVariables(Action<string> log)
        {
            log("Loading saved game state");
            //log("Item Charges & keys:\n");
            for (int i = 0; i < hasChargeItem.Count(); i++)
            {
                //log("ChargeItem[" + i + "]: " + hasChargeItem[i] + " = SavedChargeItem[" + i + "]: " + hasSavedChargeItem[i] + "\n");
                hasChargeItem[i] = hasSavedChargeItem[i];
            }
            for (int i = 0; i < hasKey.Count; i++)
            {
                //log("Key[" + i + "]: " + hasKey[i] + " = SavedKey[" + i + "]: " + hasSavedKey[i] + "\n");
                hasKey[i] = hasSavedKey[i];
            }
            //log("\nShop items:\n");
            for (int i = 0; i < hasBoughtItem.Count(); i++)
            {
                //log("\n" + Enum.GetName(typeof(Shops), i) + " shop:\n");
                for (int j = 0; j < hasBoughtItem[i].Count(); j++)
                {
                    //log("hasBoughtItem[" + i + "][" + j + "]: " + hasBoughtItem[i][j] +
                    //            " = Saved[" + i + "][" + j + "]: " + hasSavedBoughtItem[i][j] + "\n");
                    hasBoughtItem[i][j] = hasSavedBoughtItem[i][j];
                }
            }
            //log("LeafBathed: " + hasBathedLeaf + " = SavedLeafBathed: " + hasSavedFoundGreenLeaf + "\n");
            hasBathedLeaf = hasSavedBathedLeaf;
            //log("LeafFound: " + hasFoundGreenLeaf + " = SavedLeafFound: " + hasSavedWarp + "\n");
            hasFoundGreenLeaf = hasSavedFoundGreenLeaf;
            //log("hasWarp: " + hasWarp + " = SavedSavedhasWarp: " + hasSavedBathedLeaf + "\n");
            hasWarp = hasSavedWarp;
            //log("hasCatSphere: " + hasCatSphere + " = SavedhasCatSphere: " + hasSavedCatSphere + "\n");
            hasCatSphere = hasSavedCatSphere;
            log("Finished loading game state");
        }

        /// <summary>
        /// Reconstruct what items have been purchased based on what locations the server knows about.
        /// </summary>
        /// <param name="shopLocationIDs">the original location # of each shop item</param>
        /// <param name="HasLocation">Delgate to check if a given location has been obtained.</param>
        /// <returns>a list of shops, with true/false for each item in the shop</returns>
        private List<List<bool>> GetPurchaseHistory(List<List<int>> shopLocationIDs, Func<int, bool> HasLocation)
        {
            var boughtItems = new List<List<bool>>();
            foreach (var shopContents in shopLocationIDs)
                boughtItems.Add(shopContents.Select(HasLocation).ToList());
            return boughtItems;
        }
    }
}