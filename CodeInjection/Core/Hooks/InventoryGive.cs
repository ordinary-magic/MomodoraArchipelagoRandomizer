using EasyHook;
using Momo4Injection.Core;
using Momo4Injection.Core.Hooks;
using Momo4Injection.Core.Utils;
using Momo4Injection.Data;
using System;
using System.Linq;
using System.Runtime.InteropServices;

namespace Momo4Injection.Core.Hooks {
    internal class InventoryGive : IHook {
        private readonly Momo4Ipc Server;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        unsafe delegate bool HookCallback(void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5);
        private HookCallback Callback;
        private LocalHook hook;

        private readonly int NameAddressRVA = 0x8F50F4;
        private readonly string ScriptName = "gml_Script_inventoryGive";

        internal InventoryGive(Momo4Ipc server) {
            this.Server = server;
        }

        public bool Start() {
            Server.LogMessage("Hooking to Inventory Give");

            IntPtr FunctionPointer = Utilities.FindScriptPointer(NameAddressRVA, ScriptName);
            if (FunctionPointer == IntPtr.Zero) {
                Server.LogMessage($"Could not find {ScriptName} pointer in the game memory");
                return false;
            }

            Server.LogMessage($"Found address of inventoryGive at {FunctionPointer}");
            Callback = Marshal.GetDelegateForFunctionPointer<HookCallback>(FunctionPointer);

            unsafe {
                hook = LocalHook.Create(FunctionPointer, new HookCallback(OnInventoryGive), null);
                hook.ThreadACL.SetExclusiveACL(new int[0]);

                Server.LogMessage("inventoryGive hook created successfully");
            }

            return true;
        }

        private unsafe bool OnInventoryGive(void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5) {
            Server.LogMessage("InventoryGive called and intercepted!!");

            Server.LogMessage("InventoryGive: Decoding arguments");
            GMLValue[] GMLValues = Utilities.GetArguments((int)pvArg4, (IntPtr)pvArg5);

            if (GMLValues == null) {
                Server.LogMessage("InventoryGive: No data sent");
            }

            for (int i = 0; i < GMLValues.Count(); i++) {
                Server.LogMessage($"InventoryGive: Value [{i}] = {GMLValues[i].ReadValue()}");
            }

            Server.LogMessage("Returning to Callback");
            return Callback(pvArg1, pvArg2, pvArg3, pvArg4, pvArg5);
        }

        public void Dispose() {
            hook?.Dispose();
            hook = null;
        }
    }
}
