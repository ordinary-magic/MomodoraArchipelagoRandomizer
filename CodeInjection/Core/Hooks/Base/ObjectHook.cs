using System;
using System.Runtime.InteropServices;
using EasyHook;
using Momo4Injection.Core.Utils;

namespace Momo4Injection.Core.Hooks
{
    /// <summary>
    /// Intercepts a named GameMaker object event using its two-instance calling signature.
    /// </summary>
    internal abstract class ObjectHook : IHook
    {
        private readonly string eventName;
        private readonly int nameSlotRva;
        private LocalHook hook;
        private GameMakerObject originalEvent;

        /// <summary>
        /// Creates a hook for the given GameMaker object event.
        /// </summary>
        /// <param name="eventName">The full name of the object event.</param>
        /// <param name="nameSlotRva">The RVA of the slot holding the event name pointer.</param>
        protected ObjectHook(string eventName, int nameSlotRva)
        {
            this.eventName = eventName;
            this.nameSlotRva = nameSlotRva;
        }

        /// <summary>
        /// Resolves the object event and installs its hook.
        /// </summary>
        /// <returns>True when the hook was installed, otherwise false.</returns>
        public bool Start()
        {
            IntPtr functionPointer = Utilities.FindScriptPointer(nameSlotRva, eventName);
            if (functionPointer == IntPtr.Zero)
                return false;

            originalEvent = Marshal.GetDelegateForFunctionPointer<GameMakerObject>(functionPointer);
            hook = LocalHook.Create(functionPointer, new GameMakerObject(OnObjectInvocation), null);
            hook.ThreadACL.SetExclusiveACL(new int[0]);
            return true;
        }

        /// <summary>
        /// Runs the object callbacks around the original event.
        /// </summary>
        /// <param name="self">The instance receiving the event.</param>
        /// <param name="other">The other instance in the current event context.</param>
        private void OnObjectInvocation(IntPtr self, IntPtr other)
        {
            BeforeObjectCalled(self, other);
            originalEvent(self, other);
            AfterObjectCalled(self, other);
        }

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

        /// <summary>
        /// Disposes the installed object-event hook.
        /// </summary>
        public void Dispose()
        {
            hook?.Dispose();
            hook = null;
        }
    }
}
