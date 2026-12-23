using EasyHook;
using Momo4Injection.Core;
using Momo4Injection.Core.Hooks;
using Momo4Injection.Core.Utils;
using System;
using System.Runtime.InteropServices;

namespace Momo4Injection.Core.Hooks {
    internal class ShopCreate : IHook {
        private readonly Momo4Ipc Server;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        unsafe delegate IntPtr HookCallback(void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5);
        private HookCallback Callback;
        private LocalHook hook;

        private readonly int NameAddressRVA = 0x8F509C;
        private readonly string ScriptName = "gml_Script_shopCreate";

        internal ShopCreate(Momo4Ipc server) {
            this.Server = server;
        }

        public bool Start() {
            Server.LogMessage("Hooking to Shop Create");

            IntPtr FunctionPointer = Utilities.FindScriptPointer(NameAddressRVA, ScriptName);
            if (FunctionPointer == IntPtr.Zero) {
                Server.LogMessage($"Could not find {ScriptName} pointer in the game memory");
                return false;
            }

            Server.LogMessage($"Found address of shopCreate at {FunctionPointer}");
            Callback = Marshal.GetDelegateForFunctionPointer<HookCallback>(FunctionPointer);

            unsafe {
                hook = LocalHook.Create(FunctionPointer, new HookCallback(OnShopCreate), null);
                hook.ThreadACL.SetExclusiveACL(new int[0]);

                Server.LogMessage("ShopCreate: Hook created successfully");
            }

            return true;
        }

        private unsafe IntPtr OnShopCreate(void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5) {
            Server.LogMessage("ShopCreate: Called and intercepted!!");

            Server.LogMessage("ShopCreate: Returning to Callback");
            return Callback(pvArg1, pvArg2, pvArg3, pvArg4, pvArg5);
        }

        public void Dispose() {
            hook?.Dispose();
            hook = null;
        }
    }
}