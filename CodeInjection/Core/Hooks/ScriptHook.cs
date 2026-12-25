using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EasyHook;
using Momo4Injection.Core.Utils;
using Momo4Injection.Data;

namespace Momo4Injection.Core.Hooks
{
    /// <summary>
    /// Abstract parent class for all game script hooks.
    /// </summary>
    public abstract class ScriptHook: IHook
    {
        /// <summary>
        /// The memory address of the script.
        /// </summary>
        protected abstract int NameAddressRVA {get;}

        /// <summary>
        /// The short name of the script, eg "inventoryGive" for "gml_Script_inventoryGive" 
        /// </summary>
        public abstract string ShortName { get; }

        /// <summary>
        /// The full name of the script, typically "gml_Script_ShortName".
        /// </summary>
        protected virtual string ScriptName => $"gml_Script_{ShortName}";

        /// <summary>
        /// A refernce to the created hook, such that we keep it alive when used and can shut it down when complete.
        /// </summary>
        protected LocalHook hook;

        /// <summary>
        /// If true, this will log every invocation, argument, return value, and replacement performed by the hook.
        /// </summary>
        protected virtual bool PerformDebugLogging => false;

        /// <summary>
        /// Delegate with the same call signature as a GameMaker script.
        /// </summary>
        /// <param name="pvArg1">???</param>
        /// <param name="pvArg2">???</param>
        /// <param name="pvArg3">???</param>
        /// <param name="pvArg4">argc = the number of arguments in the argv array.</param>
        /// <param name="pvArg5">argv = array of GMLVar pointers representing arguments to the script.</param>
        /// <returns>A pointer to a GLLVar with the script's return value.</returns>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        public unsafe delegate IntPtr GameMakerScript(void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5);

        /// <summary>
        /// The method which we are hooking.
        /// </summary>
        protected GameMakerScript OriginalMethod;
        
        /// <summary>
        /// An IPC connection to the randomizer harness.
        /// </summary>
        protected readonly Momo4Ipc Server;
        
        /// <summary>
        /// An IPC connection to the randomizer harness.
        /// </summary>
        internal readonly Dictionary<string, IHook> HookTable;
        
        /// <summary>
        /// Create a new instance of a hook class.
        /// </summary>
        /// <param name="server">The ipc server to communicate with.</param>
        internal ScriptHook(Momo4Ipc server, Dictionary<string, IHook> hooks)
        {
            Server = server;
            HookTable = hooks;
        }

        /// <summary>
        /// Initialze this hook using the configured name and pointer address.
        /// </summary>
        /// <returns>true/false indicating if the hook was successfully created.</returns>
        public bool Start()
        {
            if (PerformDebugLogging) Server.LogMessage($"Hooking {ScriptName}");

            IntPtr FunctionPointer = Utilities.FindScriptPointer(NameAddressRVA, ScriptName);
            if (FunctionPointer == IntPtr.Zero)
            {
                Server.LogMessage($"Could not find {ScriptName} pointer in the game memory");
                return false;
            }

            if (PerformDebugLogging) Server.LogMessage($"Found address of {ShortName} at {FunctionPointer}");
            OriginalMethod = Marshal.GetDelegateForFunctionPointer<GameMakerScript>(FunctionPointer);

            unsafe
            {
                hook = LocalHook.Create(FunctionPointer, new GameMakerScript(OnScriptInvocation), null);
                hook.ThreadACL.SetExclusiveACL(new int[0]);

                if (PerformDebugLogging) Server.LogMessage($"{ScriptName}: hook created successfully");
            }

            return true;
        }
        
        /// <summary>
        /// Method which is called whenever the script is invoked.
        /// Arguments are the same ones given to the script.
        /// </summary>
        /// <returns>A pointer to the return value of the script.</returns>
        protected virtual unsafe IntPtr OnScriptInvocation(void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5)
        {
            if (PerformDebugLogging) Server.LogMessage($"{ShortName}: Called and intercepted!!");
            GMLValue*[] arguments = Utilities.GetArguments((int)pvArg4, (IntPtr)pvArg5);

            if (PerformDebugLogging)
            {
                if (arguments == null)
                    Server.LogMessage($"{ShortName}: No arguments found");

                for (int i = 0; i < arguments.Length; i++)
                {
                    if (arguments[i] == null)
                        continue;

                    Server.LogMessage($"{ShortName}: Value [{i}] = {arguments[i]->ReadValue()}");
                }
            }

            // Call the before script hook
            GMLValue* result = BeforeScriptCalled(pvArg1, pvArg2, pvArg3, arguments);

            // If it provided a custom return value, we can skip calling the original method
            if (result == null)
            
                // Call the original method (since we only edit what's at the pointer addresses, we can keep the original args)
                result = Invoke(pvArg1, pvArg2, pvArg3, pvArg4, pvArg5);

            // Log the return value if requested
            if (PerformDebugLogging)
            {
                string value = (result == (GMLValue*) 0)? "null" : $"{result->ReadValue()}";
                Server.LogMessage($"{ShortName}: Return value = {value}");
            }

            // Call the after script method, and return its result
            return (IntPtr) AfterScriptCalled(pvArg1, pvArg2, pvArg3, arguments, result);
        }

        /// <summary>
        /// Hook helper method which is called before the original method is invoked,
        ///   allowing you to adjust arguments or skip the call entirely.
        /// </summary>
        /// <param name="pvArg">The context arguments passed to the method invocation.</param>
        /// <param name="arguments">An array of pointers which make up the arguments to the script invocation.</param>
        /// <returns>
        /// A custom return value for the method. 
        /// If this is anything other than null, the original method will be skipped and this value will be returned instead.
        /// </returns>
        protected unsafe virtual GMLValue* BeforeScriptCalled(void* pvArg1, void* pvArg2, void* pvArg3, GMLValue*[] arguments) => BeforeScriptCalled(arguments);

        /// <summary>
        /// Hook helper method which is called before the original method is invoked,
        ///   allowing you to adjust arguments or skip the call entirely.
        /// </summary>
        /// <param name="arguments">An array of pointers which make up the arguments to the script invocation.</param>
        /// <returns>
        /// A custom return value for the method. 
        /// If this is anything other than null, the original method will be skipped and this value will be returned instead.
        /// </returns>
        protected unsafe virtual GMLValue* BeforeScriptCalled(GMLValue*[] arguments) => null;

        /// <summary>
        /// Hook helper method which is called after the original method is invoked (or skipped).
        /// </summary>
        /// <param name="pvArg">The contextu arguments passed to the method invocation.</param>
        /// <param name="arguments">An array of pointers which make up the arguments to the script invocation.</param>
        /// <param name="returnValue">The return value of the method.</param>
        /// <returns>The value which wil be returned by the method. Typically just returnValue.</returns>
        protected unsafe virtual GMLValue* AfterScriptCalled(void* pvArg1, void* pvArg2, void* pvArg3, GMLValue*[] arguments, GMLValue* returnValue) => AfterScriptCalled(arguments, returnValue);

        /// <summary>
        /// Hook helper method which is called after the original method is invoked (or skipped).
        /// </summary>
        /// <param name="arguments">An array of pointers which make up the arguments to the script invocation.</param>
        /// <param name="returnValue">The return value of the method.</param>
        /// <returns>The value which wil be returned by the method. Typically just returnValue.</returns>
        protected unsafe virtual GMLValue* AfterScriptCalled(GMLValue*[] arguments, GMLValue* returnValue) => returnValue;

        
        /// <summary>
        /// Try to lookup and invoke the hooked method with the given key.
        /// Note: this invocation does not trigger our hook.
        /// </summary>
        /// <returns>The result of the call, or null if it couldn't be invoked.</returns>
        protected unsafe GMLValue* TryInvoke(string key, void* pvArg1, void* pvArg2, void* pvArg3, GMLValue*[] args)
        {
            // pvArg4 looks like its just an int incorrectly labeled as a void pointer, so we just cast it
            // fixed should pin the array sequentially in memory, thus we can just grab &[0] for pvArg5 (argv)
            fixed (void* argv = &args[0])
                return TryInvoke(key, pvArg1, pvArg2, pvArg3, (void*) args.Length, argv);
        }

        /// <summary>
        /// Try to lookup and invoke the hooked method with the given key.
        /// Note: this invocation does not trigger our hook.
        /// </summary>
        /// <returns>The result of the call, or null if it couldn't be invoked.</returns>
        protected unsafe GMLValue* TryInvoke(string key, void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5)
        {
            if (HookTable.TryGetValue(key, out var hook) && hook is ScriptHook sHook)
                return sHook.Invoke(pvArg1, pvArg2, pvArg3, pvArg4, pvArg5);
            return null;
        }

        /// <summary>
        /// Manually invoke the hooked script.
        /// Note: this does not trigger our hook.
        /// </summary>
        public unsafe GMLValue* Invoke(void* pvArg1, void* pvArg2, void* pvArg3, void* pvArg4, void* pvArg5)
        {
            return (GMLValue*) OriginalMethod(pvArg1, pvArg2, pvArg3, pvArg4, pvArg5);
        }

        /// <summary>
        /// Clean up the hook.
        /// </summary>
        public virtual void Dispose()
        {
            hook?.Dispose();
            hook = null;
        }
    }
}
