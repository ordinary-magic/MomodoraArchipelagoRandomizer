using System;
using System.Collections.Generic;
using Momo4Injection.Data.Structs;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Momo4Injection.Core.Hooks.Script.Hooks
{
    /// <summary>
    /// Class to manage the inventoryGive script.
    /// </summary>
    internal class InventoryGive : ScriptHook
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
        private int CurrentRoom => Marshal.ReadInt32(IntPtr.Add(Process.GetCurrentProcess().MainModule.BaseAddress, 0x237C360));

        /// <summary>
        /// Overload the BeforeScript method in order to adjust what items are passed to the original method.
        /// </summary>
        /// <param name="arguments">Editable copies of the input values.</param>
        /// <returns>Null so the original script runs with the edited arguments.</returns>
        protected override unsafe GMLValue* BeforeScriptCalled(GMLValue[] arguments)
        {
            if (CurrentRoom != 1)
            {
                // Replace the input item
                for (int i = 0; i < arguments.Length; ++i)
                {
                    Server.LogMessage($"InventoryGive: Replacing item [{i}] with Hazel Badge");
                    arguments[i].SetReal(25);
                }
            }

            // Return null to signal the parent to call the original method.
            return null;
        }
    }
}
