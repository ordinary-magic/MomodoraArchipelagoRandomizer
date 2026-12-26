using Momo4Injection.Core.Hooks;
using Momo4Injection.Data.Structs;
using Momo4Injection.Data.Metadata;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Momo4Injection.Core.Utils {
    static internal class Utilities {

        /// <summary>
        /// Resolves a script or object event after verifying the name in the game's table.
        /// </summary>
        /// <param name="nameAddressRVA">The RVA of the slot holding the name pointer.</param>
        /// <param name="scriptName">The expected scripts name.</param>
        /// <returns>The function pointer when the name matches, <see cref="IntPtr.Zero"/> otherswise.</returns>
        public static IntPtr FindScriptPointer(int nameAddressRVA, string scriptName) {
            IntPtr FunctionPointer = IntPtr.Zero;
            IntPtr NameAddressPtr = FindPtrOfRVA(nameAddressRVA);

            if (Marshal.PtrToStringAnsi(NameAddressPtr) == scriptName) {
                FunctionPointer = FindPtrOfRVA(nameAddressRVA + IntPtr.Size);
            }

            return FunctionPointer;
        }

        /// <summary>
        ///     Reads a pointer stored at an RVA in the current process's main module.
        /// </summary>
        /// <param name="AddressRVA">The offset of the pointer slot from the module base.</param>
        /// <returns>
        ///     The pointer value stored at that slot.
        /// </returns>
        private static IntPtr FindPtrOfRVA(int AddressRVA) {
            IntPtr baseAddress = Process.GetCurrentProcess().MainModule.BaseAddress;

            unsafe {
                IntPtr CaluclatedAddress = IntPtr.Add(baseAddress, AddressRVA);
                return Marshal.ReadIntPtr(CaluclatedAddress);
            }
        }

        /// <summary>
        ///     Search for the address of a specific string of bytes in the game's memory.
        /// </summary>
        /// <param name="bytes">The byte pattern to search for</param>
        /// <param name="mask">Mask to compare an exact match or skip the comparison for each byte in <paramref name="bytes"/>.</param>
        /// <returns>
        ///     The address of the first match, or <see cref="IntPtr.Zero"/> if no match is found or the mask is shorter than the pattern lenght.
        /// </returns>
        public static IntPtr FindAddressOfBytes(byte[] bytes, string mask) {
            if (mask.Length < bytes.Length) {
                Momo4InjectionLogger.Write("Hook", $"Unable to search for target, target and mask are not the same length (targer<mask): {bytes.Length} < {mask.Length}");
                return IntPtr.Zero;
            }

            var mainModule = Process.GetCurrentProcess().MainModule;

            unsafe {
                byte* baseAddr = (byte*)mainModule.BaseAddress.ToPointer();
                int imageSize = mainModule.ModuleMemorySize - bytes.Length;

                Momo4InjectionLogger.Write("Hook", $"Main module located at {mainModule.BaseAddress}");
                Momo4InjectionLogger.Write("Hook", $"Search size: {imageSize}");

                for (int i = 0; i < imageSize; ++i)
                    if (CompareWithMask(baseAddr + i, bytes, mask))
                        return new IntPtr(baseAddr + i);
            }

            return IntPtr.Zero;
        }

        /// <summary>
        ///     Compare a region of memory to the value of a byte pattern, for values within the mask.
        /// </summary>
        /// <param name="start">Memory to compare with pattern.</param>
        /// <param name="pattern">Bytes to compare in memory.</param>
        /// <param name="mask">Bytes to use in comparisson.</param>
        /// <returns>
        ///     <c>true</c> if every compared byte matches; otherwise, <c>false</c>.
        /// </returns>
        private static unsafe bool CompareWithMask(byte* start, byte[] pattern, string mask) {
            for (int i = 0; i < pattern.Length; ++i) {
                if (mask[i] == 'x' && start[i] != pattern[i])
                    return false;
            }
            return true;
        }

        /// <summary>
        ///     Gets all the GameMaker Variables as GMLValues present in the argv array.
        /// </summary>
        /// <param name="argc">How many arguments were sent.</param>
        /// <param name="argv">Pointer to the array that holds the values.</param>
        /// <returns>Array of Game Maker Variables.</returns>
        public static unsafe GMLValue*[] GetArguments(int argc, IntPtr argv) {
            GMLValue*[] GMLValues;

            if (argc <= 0 || argv == IntPtr.Zero) {
                return new GMLValue*[0];
            }

            GMLValues = new GMLValue*[argc];

            for (int i = 0; i < argc; i++) {
                IntPtr SlotAddress = IntPtr.Add(argv, i * IntPtr.Size);
                IntPtr ValueAddress = Marshal.ReadIntPtr(SlotAddress);
                GMLValues[i] = (GMLValue*)ValueAddress.ToPointer();
            }

            return GMLValues;
        }

        /// <summary>
        /// Copies the GameMaker values supplied by the script caller.
        /// </summary>
        /// <param name="argc">The number of entries in the native argument array.</param>
        /// <param name="argv">The native array of pointers to argument values.</param>
        /// <returns>One value per argument slot, with undefined values for null slots.</returns>
        public static unsafe GMLValue[] GetCopyOfArguments(int argc, GMLValue** argv)
        {
            if (argc <= 0 || argv == null)
                return Array.Empty<GMLValue>();

            var arguments = new GMLValue[argc];
            for (int i = 0; i < argc; i++)
            {
                if (argv[i] == null)
                    arguments[i].SetUndefined();
                else
                    arguments[i] = *argv[i];
            }

            return arguments;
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
        public static unsafe IntPtr CallWithArguments(GameMakerScript gameMakerScript, IntPtr self, IntPtr other, GMLValue* result, GMLValue[] argv) {
            fixed (GMLValue* first = argv) {
                int tempArgc = argv.Length;
                GMLValue** tempArgv = stackalloc GMLValue*[tempArgc];

                for (int i = 0; i < tempArgc; i++) {
                    tempArgv[i] = first + i;
                }

                return gameMakerScript(self, other, result, tempArgc, tempArgv);
            }
        }

        /// <summary>
        /// Invokes a named script's original implementation from the current GameMaker call.
        /// </summary>
        /// <param name="injection">The session that owns the installed hooks.</param>
        /// <param name="scriptName">The full GameMaker script name.</param>
        /// <param name="self">The instance the target script runs for.</param>
        /// <param name="other">The other instance in the current event context.</param>
        /// <param name="result">The storage for the target script's result.</param>
        /// <param name="arguments">The values to pass to the target script.</param>
        /// <returns>The script's return address, or zero if it could not be invoked.</returns>
        public static unsafe IntPtr InvokeScript(string scriptName, IntPtr self, IntPtr other, GMLValue* result, GMLValue[] arguments) {
            if (Momo4Injection.GetHook(scriptName) is ScriptHook installedHook) {
                return installedHook.InvokeOriginal(self, other, result, arguments);
            }

            IntPtr functionPointer = FindScriptPointer(ScriptsMetadata.ScriptData[scriptName], scriptName);
            if (functionPointer == IntPtr.Zero) {
                return IntPtr.Zero;
            }

            var script = Marshal.GetDelegateForFunctionPointer<GameMakerScript>(functionPointer);
            return CallWithArguments(script, self, other, result, arguments);
        }
    }
}
