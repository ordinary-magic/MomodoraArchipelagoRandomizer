using System;
using System.Runtime.InteropServices;
using EasyHook;
using Momo4Injection.Core.Utils;
using Momo4Injection.Data.Structs;

namespace Momo4Injection.Core.Hooks
{
    /// <summary>
    /// Abstract parent class for all game script hooks.
    /// </summary>
    public abstract class ScriptHook: IHook
    {
        private readonly object hookLock = new object();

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
        /// The method which we are hooking.
        /// </summary>
        protected GameMakerScript OriginalMethod;

        /// <summary>
        /// An IPC connection to the randomizer harness.
        /// </summary>
        protected readonly Momo4Ipc Server;

        /// <summary>
        /// Create a new instance of a hook class.
        /// </summary>
        /// <param name="server">The IPC endpoint exposed by the host.</param>
        internal ScriptHook(Momo4Ipc server)
        {
            Server = server;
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
        /// <param name="self">The instance the script runs for.</param>
        /// <param name="other">The other instance in the current event context.</param>
        /// <param name="result">The caller-provided storage for the script's result.</param>
        /// <param name="argc">The number of entries in the argument array.</param>
        /// <param name="argv">The native array of pointers to argument values.</param>
        /// <returns>The address selected for the script's result.</returns>
        protected virtual unsafe IntPtr OnScriptInvocation(IntPtr self, IntPtr other, GMLValue* result, int argc, GMLValue** argv)
        {
            if (PerformDebugLogging) Server.LogMessage($"{ShortName}: Called and intercepted!!");
           
            GMLValue[] arguments = Utilities.GetCopyOfArguments(argc, argv);

            if (PerformDebugLogging)
            {
                if (arguments == null)
                    Server.LogMessage($"{ShortName}: No arguments found");

                for (int i = 0; i < arguments.Length; i++)
                {
                    if (argv[i] != null)
                        Server.LogMessage($"{ShortName}: Value [{i}] = {arguments[i].ReadValue()}");
                }
            }

            // Call the before script hook
            GMLValue* returnValue = BeforeScriptCalled(self, other, result, arguments);
            // If it provided a custom return value, we can skip calling the original method
            if (returnValue == null)
            {
                returnValue = (GMLValue*)Utilities.CallWithArguments(OriginalMethod, self, other, result, arguments);
            }

            if (PerformDebugLogging)
            {
                string value = (returnValue == (GMLValue*) 0)? "null" : $"{returnValue->ReadValue()}";
                Server.LogMessage($"{ShortName}: Return value = {value}");
            }

            return (IntPtr)AfterScriptCalled(self, other, returnValue, arguments);
        }

        /// <summary>
        /// Hook helper method which is called before the original method is invoked,
        /// </summary>
        /// <param name="self">The instance the script runs for.</param>
        /// <param name="other">The other instance in the current event context.</param>
        /// <param name="result">The caller-provided storage for the script's result.</param>
        /// <param name="arguments">Editable copies in the original slot order.</param>
        /// <returns>A replacement result, or null to call the original script.</returns>
        protected virtual unsafe GMLValue* BeforeScriptCalled(IntPtr self, IntPtr other, GMLValue* result, GMLValue[] arguments) => BeforeScriptCalled(arguments);

        /// <summary>
        /// Hook helper method which is called before the original method is invoked,
        /// </summary>
        /// <param name="arguments">Editable copies in the original slot order.</param>
        /// <returns>A replacement result, or null to call the original script.</returns>
        protected unsafe virtual GMLValue* BeforeScriptCalled(GMLValue[] arguments) => null;

        /// <summary>
        /// Hook helper method which is called after the original method is invoked (or skipped).
        /// </summary>
        /// <param name="self">The instance the script runs for.</param>
        /// <param name="other">The other instance in the current event context.</param>
        /// <param name="returnValue">The result from the script or the before-call hook.</param>
        /// <param name="arguments">The argument copies after the invocation.</param>
        /// <returns>The result address to send back to the caller.</returns>
        protected virtual unsafe GMLValue* AfterScriptCalled(IntPtr self, IntPtr other, GMLValue* returnValue, GMLValue[] arguments) => AfterScriptCalled(returnValue, arguments);

        /// <summary>
        /// Hook helper method which is called after the original method is invoked (or skipped).
        /// </summary>
        /// <param name="returnValue">The result from the script or the before-call hook.</param>
        /// <param name="arguments">The argument copies after the invocation.</param>
        /// <returns>The value which wil be returned by the method. Typically just returnValue.</returns>
        protected unsafe virtual GMLValue* AfterScriptCalled(GMLValue* returnValue, GMLValue[] arguments) => returnValue;

        /// <summary>
        /// Invokes the original script through the installed hook's bypass address.
        /// </summary>
        /// <param name="self">The instance the script runs for.</param>
        /// <param name="other">The other instance in the current event context.</param>
        /// <param name="result">The caller-provided storage for the script's result.</param>
        /// <param name="arguments">The values to pass to the script.</param>
        /// <returns>The script's return address, or zero if the hook is no longer installed.</returns>
        public unsafe IntPtr InvokeOriginal(IntPtr self, IntPtr other, GMLValue* result, GMLValue[] arguments)
        {
            lock (hookLock)
            {
                if (hook == null)
                    return IntPtr.Zero;

                var script = Marshal.GetDelegateForFunctionPointer<GameMakerScript>(hook.HookBypassAddress);
                return Utilities.CallWithArguments(script, self, other, result, arguments);
            }
        }

        /// <summary>
        /// Disposes the installed hook after any explicit bypass call finishes.
        /// </summary>
        public virtual void Dispose()
        {
            lock (hookLock)
            {
                hook?.Dispose();
                hook = null;
            }
        }
    }
}
