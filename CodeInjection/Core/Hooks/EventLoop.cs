using EasyHook;
using Momo4Injection.Core.Utils;
using Momo4Injection.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace Momo4Injection.Core.Hooks {
    internal class EventLoop : IHook {
        private readonly Momo4Ipc Server;
        private readonly HashSet<string> eventsFound = new HashSet<string>() { };

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        unsafe delegate bool HookCallback(void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5);
        private HookCallback Callback;
        private LocalHook hook;

        // 51 80 3D 78290B03 00 56 0F84 6C020000 53 57 8B 7C 24 1C C6 05 31A80F03 00 8B 47 08 33 DB 3B C3
        private readonly byte[] Pattern = new byte[] { 0x51, 0x80, 0x3D, 0x00, 0x00, 0x00, 0x00, 0x00, 0x56, 0x0F, 0x84, 0x00, 0x00, 0x00, 0x00, 0x53, 0x57, 0x8B, 0x7C, 0x24, 0x1C, 0xC6, 0x05, 0x00, 0x00, 0x00, 0x00, 0x00, 0x8B, 0x47, 0x08, 0x33, 0xDB, 0x3B, 0xC3 };
        private readonly string Mask = "xxx????xxxx????xxxxxxxx????xxxxxxxx";

        internal EventLoop(Momo4Ipc server) {
            this.Server = server;
        }

        public bool Start() {
            Server.LogMessage("Hooking to Event Loop");
            Server.LogMessage($"Searching for pattern: {string.Join(" ", Pattern.Select(b => $"0x{b:X2}"))}");
            Server.LogMessage($"Using mask: {Mask}");

            // Find the original method
            var addr = Utilities.FindAddressOfBytes(Pattern, Mask);
            if (addr == IntPtr.Zero) {
                Server.LogMessage("Could not find event loop's pattern in the game memory");
                return false;
            }

            Server.LogMessage($"Found address of event loop at {addr}");
            Callback = Marshal.GetDelegateForFunctionPointer<HookCallback>(addr);

            unsafe {
                hook = LocalHook.Create(addr, new HookCallback(OnEventLoop), null);
                hook.ThreadACL.SetExclusiveACL(new int[0]);

                Server.LogMessage("Hook created successfully");
            }
            return true;
        }

        private unsafe bool OnEventLoop(void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5) {
            IntPtr eventNamePtr = Marshal.ReadIntPtr(new IntPtr((byte*)pvArg3 + 0x5C));
            string eventName = Marshal.PtrToStringAnsi(eventNamePtr);

            if (!string.IsNullOrEmpty(eventName) && eventsFound.Add(eventName)) {
                Server.LogMessage($"{eventName}");
            }

            return Callback(pvArg1, pvArg2, pvArg3, pvArg4, pvArg5);
        }

        public void Dispose() {
            hook?.Dispose();
            hook = null;
        }
    }
}
