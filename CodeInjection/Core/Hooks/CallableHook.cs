using System;
using System.Runtime.InteropServices;
using EasyHook;
using Momo4Injection.Core.Utils;

namespace Momo4Injection.Core.Hooks
{
    /// <summary>
    /// Generic interface for a hook on a function which is called from within the game's code.
    /// The hook signatures and requirements are a bit too wily to pin down here, so this class is just for setup and framework code.
    /// </summary>
    /// <typeparam name="T">A delegate type represnting the method signature of the function this class hooks.</typeparam>
    public abstract class CallableHook<T> : IHook where T : Delegate
    {
        /// <summary>
        /// Lock to ensure we dont dispose of a hook while it is being used.
        /// </summary>
        protected object HookLock {get;} = new object();
        
        /// <summary>
        /// The memory address of the script.
        /// </summary>
        protected abstract int NameAddressRVA {get;}

        /// <summary>
        /// The full name of the hooked event, typically something like "gml_Script_itemGive".
        /// </summary>
        protected abstract string HookName {get;}

        /// <summary>
        /// A refernce to the created hook, such that we keep it alive when used and can shut it down when complete.
        /// </summary>
        protected LocalHook hook;
        
        /// <summary>
        /// The method which we are hooking.
        /// </summary>
        protected T OriginalMethod;

        /// <summary>
        /// An IPC connection to the randomizer harness.
        /// </summary>
        protected readonly Momo4Ipc Server;

        /// <summary>
        /// If true, this will log every invocation, argument, return value, and replacement performed by the hook.
        /// </summary>
        public virtual bool PerformDebugLogging => false;

        /// <summary>
        /// Create a new hook class.
        /// </summary>
        /// <param name="server">The ipc server used for logging and the events.</param>
        public CallableHook(Momo4Ipc server)
        {
            Server = server;
        }
        
        /// <summary>
        /// Initialze this hook using the configured name and pointer address.
        /// </summary>
        /// <returns>true/false indicating if the hook was successfully created.</returns>
        public bool Start()
        {
            if (PerformDebugLogging) Server.LogMessage($"Hooking {HookName}");

            IntPtr FunctionPointer = Utilities.FindFunctionPointer(NameAddressRVA, HookName);
            if (FunctionPointer == IntPtr.Zero)
            {
                Server.LogMessage($"Could not find {HookName} pointer in the game memory");
                return false;
            }

            if (PerformDebugLogging) Server.LogMessage($"Found address of {HookName} at {FunctionPointer}");
            OriginalMethod = Marshal.GetDelegateForFunctionPointer<T>(FunctionPointer);

            unsafe
            {
                hook = LocalHook.Create(FunctionPointer, HookInterceptMethod, null);
                hook.ThreadACL.SetExclusiveACL(new int[0]);

                if (PerformDebugLogging) Server.LogMessage($"{HookName}: hook created successfully");
            }

            return true;
        }

        /// <summary>
        /// Designate the method which will provide the hook interception.
        /// eg, new GameMakerObject(OnObjectCall) or similar.
        /// </summary>
        protected abstract T HookInterceptMethod {get;}

        /// <summary>
        /// Disposes the installed hook after any explicit bypass call finishes.
        /// </summary>
        public virtual void Dispose()
        {
            lock (HookLock)
            {
                hook?.Dispose();
                hook = null;
            }
        }
    }
}