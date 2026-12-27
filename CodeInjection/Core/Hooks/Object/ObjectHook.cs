using System;
using System.Runtime.InteropServices;

namespace Momo4Injection.Core.Hooks.Object
{
    /// <summary>
    /// Represents the native calling signature of a GameMaker object event.
    /// </summary>
    /// <param name="self">The instance receiving the event.</param>
    /// <param name="other">The other instance in the current event context.</param>
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate void GameMakerObject(IntPtr self, IntPtr other);

    /// <summary>
    /// Intercepts a named GameMaker object event using its two-instance calling signature.
    /// </summary>
    internal abstract class ObjectHook : CallableHook<GameMakerObject>
    {
        /// <summary>
        /// Creates a hook for the given GameMaker object event.
        /// </summary>
        /// <param name="eventName">The full name of the object event.</param>
        /// <param name="nameSlotRva">The RVA of the slot holding the event name pointer.</param>
        protected ObjectHook(Momo4Ipc server): base(server) {}

        /// <summary>
        /// Runs the object callbacks around the original event.
        /// </summary>
        /// <param name="self">The instance receiving the event.</param>
        /// <param name="other">The other instance in the current event context.</param>
        private void OnObjectInvocation(IntPtr self, IntPtr other)
        {
            BeforeObjectCalled(self, other);
            OriginalMethod(self, other);
            AfterObjectCalled(self, other);
        }

        /// <summary>
        /// Designate our OnObjectInvocation method as the Hook Intercept.
        /// </summary>
        protected override GameMakerObject HookInterceptMethod => OnObjectInvocation;

        /// <summary>
        /// Runs immediately before the original event.
        /// </summary>
        /// <param name="self">The instance receiving the event.</param>
        /// <param name="other">The other instance in the current event context.</param>
        protected virtual void BeforeObjectCalled(IntPtr self, IntPtr other) { }

        /// <summary>
        /// Runs after the original event returns.
        /// </summary>
        /// <param name="self">The instance receiving the event.</param>
        /// <param name="other">The other instance in the current event context.</param>
        protected virtual void AfterObjectCalled(IntPtr self, IntPtr other) { }
    }
}
