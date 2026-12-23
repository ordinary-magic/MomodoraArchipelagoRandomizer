using EasyHook;
using Momo4Injection.Core;
using Momo4Injection.Core.Hooks;
using Momo4Injection.Core.Utils;
using Momo4Injection.Data;
using System;
using System.Runtime.InteropServices;

namespace Momo4Injection.Core.Hooks {
    internal class ScriptTracer : IHook {
        private readonly Momo4Ipc Server;

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        unsafe delegate IntPtr HookCallback(void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5);
        private HookCallback Callback;
        private LocalHook hook;

        private readonly int NameAddressRVA;
        private readonly string ScriptName;
        private readonly string ShortName;

        internal ScriptTracer(Momo4Ipc server, string scriptName, int nameAddressRVA) {
            this.Server = server;
            this.ScriptName = scriptName;
            this.ShortName = scriptName.Replace("gml_Script_", "");
            this.NameAddressRVA = nameAddressRVA;
        }

        public bool Start() {
            Server.LogMessage($"Hooking to {ShortName}");

            IntPtr FunctionPointer = Utilities.FindScriptPointer(NameAddressRVA, ScriptName);
            if (FunctionPointer == IntPtr.Zero) {
                Server.LogMessage($"Could not find {ShortName} pointer in the game memory");
                return false;
            }

            Server.LogMessage($"Found address of {ShortName} at {FunctionPointer}");
            Callback = Marshal.GetDelegateForFunctionPointer<HookCallback>(FunctionPointer);

            unsafe {
                hook = LocalHook.Create(FunctionPointer, new HookCallback(OnScriptCall), null);
                hook.ThreadACL.SetExclusiveACL(new int[0]);

                Server.LogMessage($"{ShortName} hook created successfully");
            }

            return true;
        }

        private unsafe IntPtr OnScriptCall(void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5) {
            Server.LogMessage($"{ShortName} called and intercepted!!");

            Server.LogMessage($"{ShortName}: Decoding arguments");
            GMLValue*[] GMLValues = Utilities.GetArguments((int)pvArg4, (IntPtr)pvArg5);

            if (GMLValues == null) {
                Server.LogMessage($"{ShortName}: No data sent");
            }

            for (int i = 0; i < GMLValues.Length; i++) {
                if (GMLValues[i] == null) {
                    continue;
                }
                Server.LogMessage($"{ShortName}: Value [{i}] = {GMLValues[i]->ReadValue()}");
            }

            Server.LogMessage($"{ShortName}: Returning to Callback");
            return Callback(pvArg1, pvArg2, pvArg3, pvArg4, pvArg5);
        }

        public void Dispose() {
            hook?.Dispose();
            hook = null;
        }
    }
}