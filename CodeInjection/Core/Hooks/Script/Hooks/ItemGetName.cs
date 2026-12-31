using System;
using System.Collections.Generic;
using Momo4Injection.Data.Randomizer;
using Momo4Injection.Data.Structs;

namespace Momo4Injection.Core.Hooks.Script.Hooks
{
    /// <summary>
    /// Hook the itemGetName script so we can supply names for "extra" items.
    /// </summary>
    public class ItemGetName: ScriptHook
    {
        private readonly Dictionary<int, (int, string)> ItemPlacements;

        /// <summary>
        /// Creates the inventory grant hook for the current Archipelago slot.
        /// </summary>
        /// <param name="server">The IPC endpoint exposed by the host.</param>
        /// <param name="placements">The item placements supplied by the host.</param>
        public ItemGetName(Momo4Ipc server, Dictionary<int, (int, string)> placements) : base(server)
        {
            ItemPlacements = placements;
        }

        protected override int NameAddressRVA => 0x8F5174;
        public override string ShortName => "itemGetName";

        /// <inheritdoc />
        protected override unsafe GMLValue* BeforeScriptCalled(IntPtr self, IntPtr other, GMLValue* rVal, GMLValue[] arguments)
        {
            // Make sure value is the correct type before checking replacements
            if (arguments[0].ReadValue() is double itemVal) // items are double in game code for some reason
            {
                int itemId = (int)itemVal;

                // Check if the item is an archipelago item
                if (itemId == 254)
                {
                    // Get the name from the item placements list
                    //*rVal.SetString();
                    //return rVal;

                }

                // Check if the item is a randomizer item
                else if (ExtraItemInfo.Names.TryGetValue(itemId, out string name))
                {
                    //*rVal.SetString(name);
                    //return rVal;
                }
            }
            else
            {
                Server.LogMessage($"Error: {ShortName} Args[0] was {arguments[0].Type} type instead of double");
            }

            // If nothing pre-empted us, then let the call proceed as normal
            return null;
        }
    }
}