using System;

namespace Momo4Injection.Core.Hooks
{
    /// <summary>
    /// Logs calls to a configured GameMaker object event.
    /// </summary>
    internal sealed class ObjectTracer : ObjectHook
    {
        private readonly Momo4Ipc server;
        private readonly string eventName;

        /// <summary>
        /// Configures tracing for a named object event.
        /// </summary>
        /// <param name="server">The IPC endpoint exposed by the host.</param>
        /// <param name="eventName">The full name of the object event.</param>
        /// <param name="nameSlotRva">The RVA of the slot holding the event name pointer.</param>
        internal ObjectTracer(Momo4Ipc server, string eventName, int nameSlotRva)
            : base(eventName, nameSlotRva)
        {
            this.server = server;
            this.eventName = eventName;
        }

        /// <inheritdoc />
        protected override void BeforeObjectCalled(IntPtr self, IntPtr other)
        {
            server.LogMessage($"{eventName}: Called and intercepted!!");
        }
    }
}
