using Momo4Injection.Core.Utils;
using Momo4Injection.Data.Structs;
using System;
using System.Collections.Generic;

namespace Momo4Injection.Core.Hooks.Script.Hooks
{
    internal class InventoryGiveAutoEquip : ScriptHook
    {
        private readonly Dictionary<int, (int, string)> ItemPlacements;

        /// <summary>
        /// Creates the inventory grant hook for the current Archipelago slot.
        /// </summary>
        /// <param name="server">The IPC endpoint exposed by the host.</param>
        /// <param name="placements">The item placements supplied by the host.</param>
        public InventoryGiveAutoEquip(Momo4Ipc server, Dictionary<int, (int, string)> placements) : base(server)
        {
            ItemPlacements = placements;
        }

        protected override int NameAddressRVA => 0x8F51CC;
        public override string ShortName => "inventoryGiveAutoEquip";

        /// <summary>
        /// Overload the BeforeScript method in order to adjust what items are passed to the original method.
        /// </summary>
        /// <param name="self">The instance the script runs for.</param>
        /// <param name="other">The other instance in the current event context.</param>
        /// <param name="result">The caller-provided storage for the script's result.</param>
        /// <param name="arguments">Editable copies of the input values.</param>
        /// <returns>
        /// A replacement return value for the method (or null if we want to call the original).
        /// </returns>
        protected unsafe override GMLValue* BeforeScriptCalled(IntPtr self, IntPtr other, GMLValue* rVal, GMLValue[] argv)
        {
            if (Utilities.CurrentRoom != 1)
            {
                //for (int i = 0; i < argv.Length; i++) {
                //    MomodoraInjectionLogger.Write("Hook", $"{ShortName}: Replacing item [{argv[i].ReadValue()}] with Hazle Badge");
                //    argv[i].SetReal((double)ItemId.HAZLE_BADGE);
                //}
            }

            Server.LogMessage("Replacing Inventory GiveAndEquip call with Give");

            // Invoke give to skip auto-equipping the item.
            if (TryInvokeScript("gml_Script_inventoryGive", self, other, argv, Server.LogMessage, out var tempReturn))
                
                // copy the result to our allocated return buffer
                *rVal = tempReturn;

            // In either case, we want to return the provided buffer address to prevent calling the original.
            return rVal;
        }
    }
}