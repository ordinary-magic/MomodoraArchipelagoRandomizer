using System;
using System.Runtime.InteropServices;
using Momo4Injection.Core.Utils;
using Momo4Injection.Data.Metadata;
using Momo4Injection.Data.Structs;

namespace Momo4Injection.Core.Hooks.Script
{
    /// <summary>
    /// Delegate with the same call signature as a GameMaker script.
    /// </summary>
    /// <param name="self">The current instance the script runs for.</param>
    /// <param name="other">The other instance in the current context, such as a collision partner.</param>
    /// <param name="result">The caller-provided storage where the script writes its GML result.</param>
    /// <param name="argc">The number of arguments in the argv array.</param>
    /// <param name="argv">Array of GMLValue pointers representing arguments to the script.</param>
    /// <returns>The address returned by the script.</returns>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate GMLValue* GameMakerScript(IntPtr self, IntPtr other, GMLValue* result, int argc, GMLValue** argv);

    /// <summary>
    /// Abstract parent class for all game script hooks.
    /// </summary>
    public abstract class ScriptHook: CallableHook<GameMakerScript>
    {
        /// <summary>
        /// The short name of the script, eg "inventoryGive" for "gml_Script_inventoryGive" 
        /// </summary>
        public abstract string ShortName { get; }

        /// <summary>
        /// The full name of the script, typically "gml_Script_ShortName".
        /// </summary>
        protected override string HookName => $"gml_Script_{ShortName}";

        /// <summary>
        /// Create a new instance of a hook class.
        /// </summary>
        /// <param name="server">The IPC endpoint exposed by the host.</param>
        public ScriptHook(Momo4Ipc server) : base(server) {}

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
        protected virtual unsafe GMLValue* OnScriptInvocation(IntPtr self, IntPtr other, GMLValue* result, int argc, GMLValue** argv)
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
                returnValue = InvokeOriginal(self, other, result, arguments);
            }

            if (PerformDebugLogging)
            {
                string value = (returnValue == (GMLValue*) 0)? "null" : $"{returnValue->ReadValue()}";
                Server.LogMessage($"{ShortName}: Return value = {value}");
                string same = (result == returnValue)? "Identical" : "Different";
                Server.LogMessage($"{ShortName}: arg3 value = {value}, Pointer is {same}!");
            }

            return AfterScriptCalled(self, other, returnValue, arguments);
        }

        protected unsafe override GameMakerScript HookInterceptMethod => OnScriptInvocation;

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
        public unsafe GMLValue* InvokeOriginal(IntPtr self, IntPtr other, GMLValue* result, GMLValue[] arguments)
        {
            lock (HookLock)
            {
                if (hook == null)
                    return (GMLValue*) IntPtr.Zero;

                var script = Marshal.GetDelegateForFunctionPointer<GameMakerScript>(hook.HookBypassAddress);
                return CallWithArguments(script, self, other, result, arguments);
            }
        }

        /// <summary>
        /// Converts a managed argument array to the format expected by a GameMaker script and invokes the supplied delegate.
        /// </summary>
        /// <param name="gameMakerScript">The script delegate to invoke.</param>
        /// <param name="self">The instance the script runs for.</param>
        /// <param name="other">The other instance in the current event context.</param>
        /// <param name="result">The caller-provided storage for the script's result.</param>
        /// <param name="argv">The argument values.</param>
        /// <returns>The address returned by the script.</returns>
        protected static unsafe GMLValue* CallWithArguments(GameMakerScript gameMakerScript, IntPtr self, IntPtr other, GMLValue* rval, GMLValue[] argv)
        {
            // Allocate a temporary copy of the managed argument list for the native code to use
            fixed (GMLValue* first = argv) {
                int tempArgc = argv.Length;
                GMLValue** tempArgv = stackalloc GMLValue*[tempArgc];

                for (int i = 0; i < tempArgc; i++) {
                    tempArgv[i] = first + i;
                }

                return gameMakerScript(self, other, rval, tempArgc, tempArgv);
            }
        }

        /// <summary>
        /// Invokes a named script's original implementation from the current GameMaker call.
        /// </summary>
        /// <param name="scriptName">The full GameMaker script name.</param>
        /// <param name="self">The instance the target script runs for.</param>
        /// <param name="other">The other instance in the current event context.</param>
        /// <param name="arguments">The values to pass to the target script.</param>
        /// <param name="log">An action to log a message.</param>
        /// <param name="result">The object returend by the script invocation. This is only valid if the function returned true</param>
        /// <returns>True if the hook was sucessfully invoked, false otherwise.</returns>
        public unsafe static bool TryInvokeScript(string scriptName, IntPtr self, IntPtr other, GMLValue[] arguments, Action<string> log, out GMLValue result) {
            fixed (GMLValue* rVal = &result)
            {
                result = new GMLValue();
                GMLValue* funcResult;

                // Check if we have an existing hook, and if so invoke it.
                if (Momo4Injection.GetHook(scriptName) is ScriptHook installedHook)
                {
                    funcResult = installedHook.InvokeOriginal(self, other, rVal, arguments);
                }
                else
                {
                    // If no hook was found, next check if we know where to find the function
                    IntPtr functionPointer = Utilities.FindFunctionPointer(ScriptsMetadata.ScriptData[scriptName], scriptName);
                    if (functionPointer == IntPtr.Zero) {
                        return false;
                    }

                    // Finally, try to directly invoke the un-hooked function
                    var script = Marshal.GetDelegateForFunctionPointer<GameMakerScript>(functionPointer);
                    funcResult = CallWithArguments(script, self, other, rVal, arguments);
                }

                if (rVal != funcResult)
                    log($"Warning: {scriptName} returned a different pointer ({(int)funcResult}) than it was given {(int)rVal}).");

                return true;
            }
        }

        /// <summary>
        /// Invoke the original script, without its return value or state pointers.
        /// Likely needed in some form.
        /// </summary>
        protected unsafe GMLValue InvokeSimplified(GMLValue[] arguments)
        {
            GMLValue rVal;
            InvokeOriginal(IntPtr.Zero, IntPtr.Zero, &rVal, arguments);
            return rVal;
        }
    }
}
