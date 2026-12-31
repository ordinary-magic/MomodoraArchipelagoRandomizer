using System.Collections.Generic;
using Momo4Injection.Data.Structs;
using Momo4Injection.Core.Utils;
using Momo4Injection.Data.Randomizer;
using System;

namespace Momo4Injection.Core.Hooks.Script.Hooks
{
    /// <summary>
    /// Class to manage the inventoryGive script.
    /// </summary>
    internal class InventoryGive : ScriptHook, ICanGiveItem
    {
        private readonly Dictionary<int, (int, string)> ItemPlacements;

        /// <summary>
        /// Creates the inventory grant hook for the current Archipelago slot.
        /// </summary>
        /// <param name="server">The IPC endpoint exposed by the host.</param>
        /// <param name="placements">The item placements supplied by the host.</param>
        public InventoryGive(Momo4Ipc server, Dictionary<int, (int, string)> placements) : base(server)
        {
            ItemPlacements = placements;
        }

        protected override int NameAddressRVA => 0x8F50F4;
        public override string ShortName => "inventoryGive";

        /// <inheritdoc/>
        protected override unsafe GMLValue* BeforeScriptCalled(IntPtr self, IntPtr other, GMLValue* result, GMLValue[] arguments)
        {
            int room = Utilities.CurrentRoom;

            // If we are respawning or loading a save, don't interfere
            if (room == 1) // room == 1 on the death screen
                return null;

            // Check the player is about to pick up a randomized item.
            if (arguments[0].ReadValue() is double original) // item values are double in game code for some reason
            {
                int locationId = PickupLocations.GetLocationId((Items)original, room);
                if (ItemPlacements.TryGetValue(locationId, out var value))
                {
                    (int id, string name) = value;

                    // If the replacement is a real item, give it to them.
                    if (CanGiveItem((Items) id))
                    {
                        Server.LogMessage($"Replacing With Randomized Item: {name}");
                        arguments[0].SetReal(id);
                    }

                    // Otherwise, we dont give it to them, and must handle it differently
                    else
                    {
                        Server.LogMessage($"Awarding Non-Inventory Item: {name}");
                        Momo4Injection.GiveItemToPlayer((Items) id);
                        
                        return result; // skip the original give method.
                    }
                }
            }
            else
            {
                Server.LogMessage($"Error: {ShortName} Args[0] was {arguments[0].Type} type instead of double");
            }

            // Return null to signal the parent to call the original method.
            return null;
        }

        /// <inheritdoc/>
        public bool CanGiveItem(Items item)
        {
            if (item.IsRealItem())
                // if (item.IsInventoryItem())
                    return true;
            
            return false;
        }

        /// <inheritdoc/>
        public void GiveItem(Items item)
            => InvokeSimplified(new GMLValue[] {new GMLValue() {ValueReal = (int)item}});
    }
}
