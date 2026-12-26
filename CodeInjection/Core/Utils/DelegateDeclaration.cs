using Momo4Injection.Data.Structs;
using System;
using System.Runtime.InteropServices;

namespace Momo4Injection.Core.Hooks {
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
    public unsafe delegate IntPtr GameMakerScript(IntPtr self, IntPtr other, GMLValue* result, int argc, GMLValue** argv);

    /// <summary>
    /// Represents the native calling signature of a GameMaker object event.
    /// </summary>
    /// <param name="self">The instance receiving the event.</param>
    /// <param name="other">The other instance in the current event context.</param>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public unsafe delegate void GameMakerObject(IntPtr self, IntPtr other);
}
