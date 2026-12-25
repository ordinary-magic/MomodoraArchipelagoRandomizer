using System;
using System.Collections.Generic;
using Momo4Injection.Data;

namespace Momo4Injection.Core.Hooks
{
    /// <summary>
    /// Class to manage the inventoryGive script.
    /// </summary>
    internal class InventoryGive : ScriptHook
    {
        private readonly Dictionary<int, (int, string)> ItemPlacements;

        public InventoryGive(Momo4Ipc server, Dictionary<int, (int, string)> placements, Dictionary<string, IHook> hooks) : base(server, hooks)
        {
            ItemPlacements = placements;
        }

        protected override int NameAddressRVA => 0x8F50F4;
        public override string ShortName => "inventoryGive";

        /// <summary>
        /// Overload the BeforeScript method in order to adjust what items are passed to the original method.
        /// </summary>
        /// <param name="arguments">An array of pointers which make up the arguments to the script invocation.</param>
        /// <returns>
        /// A replacement return value for the method (or null if we want to call the original).
        /// </returns>
        protected unsafe override GMLValue* BeforeScriptCalled(GMLValue*[] arguments)
        {
            // Replace the input item
            for (int i = 0; i<arguments.Length ; ++i)
            {
                Server.LogMessage($"InventoryGive: Replacing item [{i}] with Hazel Badge");
                arguments[i]->SetReal(25);
            }

            // Return null to signal the parent to call the original method.
            return null;
        }

        /*
        // Debug: add an extra call to give away an ivory bug
        // Notes: this seems to actually add an additional stack of ivory bugs, rather than the bug itself.
        protected override unsafe GMLValue* BeforeScriptCalled(void* pvArg1, void* pvArg2, void* pvArg3, GMLValue*[] arguments)
        {
            // Debug: give a free ivory bug with every call
            Server.LogMessage("Giving away a bonus ivory bug");
            GMLValue IvoryBug =  new GMLValue() { ValueReal = 34 };
            GMLValue*[] args = new GMLValue*[] { &IvoryBug };
            TryInvoke("InventoryGive", pvArg1, pvArg2, pvArg3, args);

            return BeforeScriptCalled(arguments);
        }
        */
    }
}
