using Momo4Injection.Core.Utils;
using Momo4Injection.Data.Enums;
using Momo4Injection.Data.Structs;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Momo4Injection.Core.Hooks
{
    internal class InventoryHasItem : ScriptHook
    {
        internal const string FullName = "gml_Script_inventoryHasItem";

        private readonly Dictionary<int, (int, string)> ItemPlacements;

        /// <summary>
        /// Creates the inventory grant hook for the current Archipelago slot.
        /// </summary>
        /// <param name="server">The IPC endpoint exposed by the host.</param>
        /// <param name="placements">The item placements supplied by the host.</param>
        public InventoryHasItem(Momo4Ipc server, Dictionary<int, (int, string)> placements) : base(server)
        {
            ItemPlacements = placements;
        }

        protected override int NameAddressRVA => 0x8F51AC;
        public override string ShortName => "inventoryHasItem";
        protected override string ScriptName => FullName;
        private int CurrentRoom => Marshal.ReadInt32(IntPtr.Add(Process.GetCurrentProcess().MainModule.BaseAddress, 0x237C360));


        /// <summary>
        /// Overload the BeforeScript method in order to adjust what items are passed to the original method.
        /// </summary>
        /// <param name="argv">An array of pointers which make up the arguments to the script invocation.</param>
        /// <returns>
        /// A replacement return value for the method (or null if we want to call the original).
        /// </returns>
        protected unsafe override GMLValue* BeforeScriptCalled(IntPtr self, IntPtr other, GMLValue* result, GMLValue[] argv) {
            if (CurrentRoom == 126) { // dirty shroom location
                if (argv.Length <= 0 || argv == null) {
                    Server.LogMessage($"{ShortName}: No data sent");
                }

                for (int i = 0; i < argv.Length; i++) {
                    if (argv[i].ReadValue() is double itemId && itemId == 32) { // check for dirty shroom
                        Server.LogMessage($"{ShortName}: Value [{i}] = {argv[i].ReadValue()}");
                        Server.LogMessage($"{ShortName}: Replacing request of [{argv[i].ReadValue()}] with Randomizer item [51]"); // cf_bow_speed, collected after Frida
                        argv[i].SetReal(51);
                    }
                }
            }

            return null;
        }
    }
}
